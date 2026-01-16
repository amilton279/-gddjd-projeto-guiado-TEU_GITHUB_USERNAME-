using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingController : MonoBehaviour
{
    // Referência ao Volume da cena
    public Volume volume;

    // Perfis de pós-processamento
    public VolumeProfile normalProfile;
    public VolumeProfile dramaticProfile;

    // Efeitos controlados por código
    private Bloom bloom;
    private Vignette vignette;

    // Controlo do efeito pulsante
    public bool pulseEffect = false;
    public float pulseSpeed = 2f;

    void Start()
    {
        // Obtém referências aos efeitos no profile ativo
        if (volume.profile.TryGet(out bloom))
        {
            bloom.active = true;
        }

        if (volume.profile.TryGet(out vignette))
        {
            vignette.active = false;
        }
    }

    void Update()
    {
        // U - Alternar entre dois perfis
        if (Input.GetKeyDown(KeyCode.U))
        {
            ToggleProfile();
        }

        // I - Ativar / desativar o Bloom
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleBloom();
        }

        // O - Ativar / desativar o efeito pulsante
        if (Input.GetKeyDown(KeyCode.O))
        {
            pulseEffect = !pulseEffect;
            vignette.active = pulseEffect;
        }

        // Atualiza o efeito pulsante ao longo do tempo
        if (pulseEffect && vignette != null)
        {
            PulseVignette();
        }
    }

    // Alterna entre dois perfis de pós-processamento
    void ToggleProfile()
    {
        if (volume.profile == normalProfile)
        {
            volume.profile = dramaticProfile;
        }
        else
        {
            volume.profile = normalProfile;
        }
    }

    // Liga ou desliga o Bloom
    void ToggleBloom()
    {
        if (bloom != null)
        {
            bloom.active = !bloom.active;
        }
    }

    // Efeito pulsante baseado no tempo
    void PulseVignette()
    {
        float pulseValue = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        vignette.intensity.value = Mathf.Lerp(0.1f, 0.5f, pulseValue);
    }
}
