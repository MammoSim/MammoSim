using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Pruebas de ApiClient en modo "datos de ejemplo" (usa MockApi, sin red).
// El modo real (UnityWebRequest: encabezado Authorization, 401 -> OnTokenExpired, 404, 409, timeout)
// no se puede probar aquí sin un servidor o sin aislar UnityWebRequest detrás de una interfaz.
public class ApiClientTests
{
    const string RutaCaso = "/sesiones/ses_prueba_001/casos/caso_001/";

    GameObject _go;
    ApiClient _api;

    // MockApi guarda el caso y las decisiones en campos estáticos: se limpian para que las pruebas
    // no dependan del orden.
    static void ReiniciarMock()
    {
        const BindingFlags estatico = BindingFlags.NonPublic | BindingFlags.Static;
        foreach (var campo in new[] { "casoActual", "decisionInicial", "recomendacionIA", "decisionFinal" })
            typeof(MockApi).GetField(campo, estatico).SetValue(null, null);
    }

    [SetUp]
    public void SetUp()
    {
        ReiniciarMock();
        _go = new GameObject("ApiClient_Test");
        _api = _go.AddComponent<ApiClient>();
        typeof(ApiClient).GetField("usarDatosDeEjemplo", BindingFlags.NonPublic | BindingFlags.Instance)
            .SetValue(_api, true);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
        ReiniciarMock();
    }

    // Carga el caso_001 en el mock (el mock necesita un caso activo para responder lo demás).
    IEnumerator CargarCaso(System.Action<string> alFallar)
    {
        yield return _api.Get<CasoDto>("/casos/caso_001", c => { }, alFallar);
    }

    // ---------- GET ----------
    [UnityTest]
    public IEnumerator Get_entrega_el_caso_pedido()
    {
        CasoDto caso = null;
        string error = null;

        yield return _api.Get<CasoDto>("/casos/caso_001", c => caso = c, e => error = e);

        Assert.IsNull(error);
        Assert.IsNotNull(caso);
        Assert.AreEqual("caso_001", caso.id_caso);
    }

    [UnityTest]
    public IEnumerator Get_de_una_ruta_sin_datos_llama_a_Fail()
    {
        CasoDto caso = null;
        string error = null;
        LogAssert.Expect(LogType.Warning, new Regex("No se encontró el caso caso_999"));

        yield return _api.Get<CasoDto>("/casos/caso_999", c => caso = c, e => error = e);

        Assert.IsNull(caso);
        Assert.AreEqual("Sin datos para esta ruta", error);
    }

    // ---------- POST ----------
    [UnityTest]
    public IEnumerator Post_de_sesiones_entrega_la_sesion()
    {
        SesionRes sesion = null;
        string error = null;

        yield return _api.Post<VacioReq, SesionRes>("/sesiones", new VacioReq(), s => sesion = s, e => error = e);

        Assert.IsNull(error);
        Assert.IsNotNull(sesion);
        Assert.AreEqual("ses_prueba_001", sesion.sesion_id);
        CollectionAssert.Contains(sesion.casos_asignados, "caso_001");
    }

    [UnityTest]
    public IEnumerator Post_de_respuesta_entrega_la_evaluacion()
    {
        RespuestaRes resultado = null;
        string error = null;

        yield return CargarCaso(e => error = e);
        yield return _api.Post<RespuestaReq, RespuestaRes>(RutaCaso + "respuestas",
            new RespuestaReq { numero_pregunta = 1, opcion = "A" }, r => resultado = r, e => error = e);

        Assert.IsNull(error);
        Assert.IsNotNull(resultado);
        CollectionAssert.Contains(new[] { "A", "B", "C", "D" }, resultado.opcion_correcta);
        Assert.AreEqual(resultado.opcion_correcta == "A", resultado.correcta);
        Assert.IsNotEmpty(resultado.explicacion);
    }

    [UnityTest]
    public IEnumerator Post_sin_caso_cargado_llama_a_Fail()
    {
        RespuestaRes resultado = null;
        string error = null;
        LogAssert.Expect(LogType.Error, new Regex("Debes cargar un caso antes de responder"));

        yield return _api.Post<RespuestaReq, RespuestaRes>(RutaCaso + "respuestas",
            new RespuestaReq { numero_pregunta = 1, opcion = "A" }, r => resultado = r, e => error = e);

        Assert.IsNull(resultado);
        Assert.AreEqual("Sin datos para esta ruta", error);
    }

    [UnityTest]
    public IEnumerator Post_de_decision_inicial_entrega_la_recomendacion_de_la_IA()
    {
        RecomendacionRes recomendacion = null;
        string error = null;

        yield return CargarCaso(e => error = e);
        yield return _api.Post<DecisionReq, RecomendacionRes>(RutaCaso + "decision-inicial",
            new DecisionReq { decision = "biopsiar" }, r => recomendacion = r, e => error = e);

        Assert.IsNull(error);
        Assert.IsNotNull(recomendacion);
        Assert.IsNotEmpty(recomendacion.conducta);
        Assert.IsNotEmpty(recomendacion.texto);
    }

    [UnityTest]
    public IEnumerator Post_de_decision_final_entrega_el_resultado_del_caso()
    {
        ResultadoCasoRes resultado = null;
        string error = null;

        yield return CargarCaso(e => error = e);
        yield return _api.Post<DecisionReq, RecomendacionRes>(RutaCaso + "decision-inicial",
            new DecisionReq { decision = "biopsiar" }, r => { }, e => error = e);
        yield return _api.Post<DecisionReq, ResultadoCasoRes>(RutaCaso + "decision-final",
            new DecisionReq { decision = "biopsiar" }, r => resultado = r, e => error = e);

        Assert.IsNull(error);
        Assert.IsNotNull(resultado);
        Assert.AreEqual(resultado.acierto_inicial, resultado.acierto_final,
            "Misma decisión al inicio y al final: ambos aciertos deben coincidir");
        Assert.IsNotEmpty(resultado.hallazgos);
        Assert.IsNotEmpty(resultado.retroalimentacion);
    }

    // ---------- Token ----------
    [Test]
    public void SetToken_acepta_un_token_sin_lanzar_excepcion()
    {
        Assert.DoesNotThrow(() => _api.SetToken("token-de-prueba"));
    }
}
