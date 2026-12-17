using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class END : MonoBehaviour
{
    public float segundos = 0.3f;
    public Image negro;
    public TMP_Text texto;

    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(EsperarYEjecutar());
    }

    IEnumerator EsperarYEjecutar()
    {
        CambiarOpacidad(0.3f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.4f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.5f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.6f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.7f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.8f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(0.9f);
        yield return new WaitForSeconds(segundos);
        CambiarOpacidad(1f);
        yield return new WaitForSeconds(segundos*2);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void CambiarOpacidad(float alpha)
    {
        Color colorNegro = negro.color;
        colorNegro.a = alpha;
        negro.color = colorNegro;

        Color colorTexto = texto.color;
        colorTexto.a = alpha;
        texto.color = colorTexto;
    }
}