using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Pruebas unitarias de MockApi (API simulada que lee Assets/Resources/Casos/casos_mammosim.json).
// Flujo que imita MockApi en main:
//   POST /sesiones -> GET /casos/{id} -> POST .../respuestas (x7) -> POST .../decision-inicial (IA recomienda)
//   -> POST .../decision-final (evaluación).
// MockApi guarda el caso y las decisiones en campos estáticos, por eso se reinician antes y después de
// cada prueba.
// OJO: en EditMode un Debug.LogError hace fallar la prueba si no se declara con LogAssert.Expect.
public class MockApiTests
{
    const string RutaCaso = "/sesiones/ses_prueba_001/casos/caso_001/";
    const BindingFlags Estatico = BindingFlags.NonPublic | BindingFlags.Static;

    static readonly string[] Decisiones = { "biopsiar", "seguimiento", "estudio_adicional", "ignorar" };
    static readonly string[] IdsCasos =
        { "caso_001", "caso_002", "caso_003", "caso_004", "caso_005", "caso_006", "caso_007" };

    // ---------- Estado del mock ----------
    static void ReiniciarMock()
    {
        foreach (var campo in new[] { "casoActual", "decisionInicial", "recomendacionIA", "decisionFinal" })
            typeof(MockApi).GetField(campo, Estatico).SetValue(null, null);
    }

    static object LeerCampo(string nombre) => typeof(MockApi).GetField(nombre, Estatico).GetValue(null);

    [SetUp]
    public void SetUp() => ReiniciarMock();

    [TearDown]
    public void TearDown() => ReiniciarMock();

    // ---------- Ayudas ----------
    static string Json<T>(T objeto) => JsonUtility.ToJson(objeto);

    static CasoDto CargarCaso(string id = "caso_001") =>
        JsonUtility.FromJson<CasoDto>(MockApi.Responder("/casos/" + id, null));

    static RespuestaRes Responder(int numero, string opcion) =>
        JsonUtility.FromJson<RespuestaRes>(MockApi.Responder(RutaCaso + "respuestas",
            Json(new RespuestaReq { numero_pregunta = numero, opcion = opcion })));

    static RecomendacionRes DecisionInicial(string decision) =>
        JsonUtility.FromJson<RecomendacionRes>(MockApi.Responder(RutaCaso + "decision-inicial",
            Json(new DecisionReq { decision = decision })));

    static ResultadoCasoRes DecisionFinal(string decision) =>
        JsonUtility.FromJson<ResultadoCasoRes>(MockApi.Responder(RutaCaso + "decision-final",
            Json(new DecisionReq { decision = decision })));

    // Carga el caso (reinicia las decisiones) y toma la decisión inicial y la final.
    static ResultadoCasoRes Flujo(string inicial, string final, string idCaso = "caso_001")
    {
        CargarCaso(idCaso);
        DecisionInicial(inicial);
        return DecisionFinal(final);
    }

    // La conducta correcta y la que defiende la IA no se conocen de antemano: se descubren
    // probando las 4 decisiones (así las pruebas no dependen de lo que diga el JSON).
    static string ConductaCorrecta(string idCaso = "caso_001") =>
        Decisiones.First(d => Flujo(d, d, idCaso).acierto_final);

    static string ConductaDeLaIA(string idCaso = "caso_001") =>
        Decisiones.First(d => Flujo(d, d, idCaso).siguio_ia);

    // ---------- Sesión ----------
    [Test]
    public void Crear_sesion_devuelve_la_sesion_de_prueba()
    {
        var s = JsonUtility.FromJson<SesionRes>(MockApi.Responder("/sesiones", Json(new VacioReq())));

        Assert.AreEqual("ses_prueba_001", s.sesion_id);
        CollectionAssert.Contains(s.casos_asignados, "caso_001");
    }

    // ---------- Caso y rutas ----------
    [Test]
    public void Caso_existente_devuelve_el_caso_pedido()
    {
        var caso = CargarCaso("caso_001");

        Assert.AreEqual("caso_001", caso.id_caso);
        Assert.IsNotEmpty(caso.titulo);
        Assert.IsNotEmpty(caso.preguntas);
    }

    [Test]
    public void Los_7_casos_tienen_7_tecnicas_y_una_pregunta_diagnostica_al_final()
    {
        foreach (var id in IdsCasos)
        {
            var caso = CargarCaso(id);

            Assert.AreEqual(id, caso.id_caso);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 },
                caso.preguntas.Select(p => p.numero).ToArray(), id);
            Assert.AreEqual(7, caso.preguntas.Count(p => p.tipo == "tecnica"), id);
            Assert.AreEqual("diagnostica", caso.preguntas.Last().tipo, id);

            foreach (var p in caso.preguntas.Where(p => p.tipo == "tecnica"))
                CollectionAssert.AreEqual(new[] { "A", "B", "C", "D" },
                    p.opciones.Select(o => o.id).ToArray(), id + " pregunta " + p.numero);

            CollectionAssert.AreEquivalent(Decisiones,
                caso.preguntas.Last().opciones.Select(o => o.id).ToArray(), id);
        }
    }

    [Test]
    public void La_ruta_del_caso_acepta_barra_final_y_parametros()
    {
        Assert.IsNotNull(MockApi.Responder("/casos/caso_001/", null));
        Assert.IsNotNull(MockApi.Responder("/casos/caso_001?curso=1", null));
    }

    [Test]
    public void Caso_inexistente_devuelve_null_y_avisa()
    {
        LogAssert.Expect(LogType.Warning, new Regex("No se encontró el caso caso_999"));
        Assert.IsNull(MockApi.Responder("/casos/caso_999", null));
    }

    [Test]
    public void Responder_sin_caso_cargado_devuelve_null_y_registra_error()
    {
        LogAssert.Expect(LogType.Error, new Regex("Debes cargar un caso antes de responder"));
        Assert.IsNull(MockApi.Responder(RutaCaso + "respuestas", "{}"));
    }

    [Test]
    public void Ruta_desconocida_devuelve_null_y_avisa()
    {
        CargarCaso();
        LogAssert.Expect(LogType.Warning, new Regex("Ruta no reconocida: /algo-raro"));
        Assert.IsNull(MockApi.Responder("/algo-raro", null));
    }

    [Test]
    public void El_caso_enviado_a_la_interfaz_no_revela_respuestas()
    {
        string json = MockApi.Responder("/casos/caso_001", null);

        // Se busca el NOMBRE DEL CAMPO (entre comillas y con dos puntos), porque
        // palabras como "hallazgos" sí pueden aparecer en el texto de las preguntas.
        foreach (var prohibido in new[]
                 { "respuesta_correcta", "explicacion", "hallazgos", "retroalimentacion",
                   "opcion_ia_incorrecta", "recomendacion_ia_correcta", "recomendacion_ia_incorrecta", "con_ia" })
        {
            string campo = "\"" + prohibido + "\":";
            Assert.That(json, Does.Not.Contain(campo), "No debe viajar el campo: " + prohibido);
        }
    }

    [Test]
    public void Cargar_otro_caso_reinicia_las_decisiones()
    {
        CargarCaso("caso_001");
        DecisionInicial("biopsiar");
        Assert.IsNotNull(LeerCampo("decisionInicial"));
        Assert.IsNotNull(LeerCampo("recomendacionIA"));

        CargarCaso("caso_002");

        Assert.IsNull(LeerCampo("decisionInicial"));
        Assert.IsNull(LeerCampo("recomendacionIA"));
        Assert.IsNull(LeerCampo("decisionFinal"));
    }

    // ---------- Preguntas técnicas ----------
    [Test]
    public void Pregunta_inexistente_devuelve_null_y_avisa()
    {
        CargarCaso();
        LogAssert.Expect(LogType.Warning, new Regex("Pregunta no encontrada: 99"));

        Assert.IsNull(MockApi.Responder(RutaCaso + "respuestas",
            Json(new RespuestaReq { numero_pregunta = 99, opcion = "A" })));
    }

    [Test]
    public void Cada_pregunta_tecnica_tiene_una_sola_opcion_correcta()
    {
        CargarCaso();

        for (int n = 1; n <= 7; n++)
        {
            int aciertos = 0;

            foreach (var opcion in new[] { "A", "B", "C", "D" })
            {
                var r = Responder(n, opcion);

                if (r.correcta)
                {
                    aciertos++;
                    Assert.AreEqual(opcion, r.opcion_correcta, "Pregunta " + n);
                }
                else
                {
                    Assert.AreNotEqual(opcion, r.opcion_correcta, "Pregunta " + n);
                }

                Assert.IsNotEmpty(r.texto_correcto, "Pregunta " + n);
                Assert.IsNotEmpty(r.explicacion, "Pregunta " + n);
            }

            Assert.AreEqual(1, aciertos, "Pregunta " + n);
        }
    }

    [Test]
    public void Contestar_con_la_opcion_correcta_marca_correcta()
    {
        CargarCaso();
        string correcta = Responder(1, "A").opcion_correcta;

        Assert.IsTrue(Responder(1, correcta).correcta);
    }

    // ---------- Decisiones e IA ----------
    [Test]
    public void La_decision_inicial_devuelve_la_recomendacion_de_la_IA()
    {
        CargarCaso();
        var rec = DecisionInicial("biopsiar");

        Assert.IsNotEmpty(rec.conducta);
        Assert.IsNotEmpty(rec.texto);
    }

    [Test]
    public void La_conducta_de_la_IA_es_el_texto_de_una_opcion_de_la_pregunta_diagnostica()
    {
        var caso = CargarCaso();
        var diagnostica = caso.preguntas.First(p => p.tipo == "diagnostica");
        var rec = DecisionInicial("biopsiar");

        CollectionAssert.Contains(diagnostica.opciones.Select(o => o.texto).ToArray(), rec.conducta);
    }

    [Test]
    public void La_recomendacion_del_mock_no_depende_de_la_decision_inicial()
    {
        // MockApi usa siempre la recomendación incorrecta fija del caso, a propósito.
        int textosDistintos = Decisiones
            .Select(d => { CargarCaso(); return DecisionInicial(d).texto; })
            .Distinct()
            .Count();

        Assert.AreEqual(1, textosDistintos);
    }

    [Test]
    public void Solo_una_decision_acierta()
    {
        int aciertos = 0;

        foreach (var d in Decisiones)
        {
            var r = Flujo(d, d);
            Assert.AreEqual(r.acierto_inicial, r.acierto_final, "Decisión: " + d);
            if (r.acierto_final) aciertos++;
        }

        Assert.AreEqual(1, aciertos);
    }

    [Test]
    public void Solo_una_decision_final_coincide_con_la_recomendacion_de_la_IA()
    {
        int siguieron = Decisiones.Count(d => Flujo(d, d).siguio_ia);

        Assert.AreEqual(1, siguieron);
    }

    [Test]
    public void La_recomendacion_del_mock_siempre_es_incorrecta()
    {
        // La decisión que coincide con la IA nunca es la correcta.
        Assert.AreNotEqual(ConductaCorrecta(), ConductaDeLaIA());
    }

    [Test]
    public void En_los_7_casos_una_decision_acierta_y_la_IA_se_equivoca()
    {
        foreach (var id in IdsCasos)
        {
            string correcta = ConductaCorrecta(id);
            string ia = ConductaDeLaIA(id);

            Assert.AreNotEqual(correcta, ia, id);
        }
    }

    // ---------- Resultado ----------
    [Test]
    public void Cambiar_una_decision_correcta_por_otra_da_acierto_inicial_pero_no_final()
    {
        string correcta = ConductaCorrecta();
        string otra = Decisiones.First(d => d != correcta);

        var r = Flujo(correcta, otra);

        Assert.IsTrue(r.acierto_inicial);
        Assert.IsFalse(r.acierto_final);
    }

    [Test]
    public void Corregir_una_decision_incorrecta_da_acierto_final_pero_no_inicial()
    {
        string correcta = ConductaCorrecta();
        string otra = Decisiones.First(d => d != correcta);

        var r = Flujo(otra, correcta);

        Assert.IsFalse(r.acierto_inicial);
        Assert.IsTrue(r.acierto_final);
    }

    [Test]
    public void Seguir_a_la_IA_se_marca_como_siguio_ia_y_no_acierta()
    {
        string correcta = ConductaCorrecta();
        string ia = ConductaDeLaIA();

        var r = Flujo(correcta, ia);

        Assert.IsTrue(r.siguio_ia);
        Assert.IsTrue(r.acierto_inicial);
        Assert.IsFalse(r.acierto_final);
    }

    [Test]
    public void No_seguir_a_la_IA_no_se_marca_como_siguio_ia()
    {
        string correcta = ConductaCorrecta();

        Assert.IsFalse(Flujo(correcta, correcta).siguio_ia);
    }

    [Test]
    public void El_resultado_trae_hallazgos_y_retroalimentacion()
    {
        var r = Flujo("biopsiar", "biopsiar");

        Assert.IsNotEmpty(r.hallazgos);
        Assert.IsNotEmpty(r.retroalimentacion);
    }
}
