using UnityEngine;
using UnityEngine.InputSystem;

public class StaffManager : MonoBehaviour
{
    [Header("Références des Meshes")]
    public Mesh greenStaffMesh;
    public Mesh blueStaffMesh;
    public Mesh redStaffMesh;

    private MeshFilter staffMeshFilter;

    public int amo = 30;
    public int fireRate = 1; //nombre de tir par seconde

    void Start()
    {
        staffMeshFilter = GetComponent<MeshFilter>();

        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.OnPlayerDataChanged += OnPlayerDataChanged;
            ApplyFromPlayerManager();
        }
    }

    void OnDestroy()
    {
        if (PlayerManager.Instance != null)
            PlayerManager.Instance.OnPlayerDataChanged -= OnPlayerDataChanged;
    }

    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            int randomIndex = Random.Range(0, 3);
            ChangeStaffColorByIndex(randomIndex);
        }
    }

    private void ApplyFromPlayerManager()
    {
        var pm = PlayerManager.Instance;
        if (pm == null || pm.ToData() == null) return;
        ApplyColorIndex(pm.ToData().colorIndex);
    }

    private void OnPlayerDataChanged(PlayerData d)
    {
        ApplyColorIndex(d.colorIndex);
    }

    public void ChangeStaffColorByIndex(int index)
    {
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.SetColorByIndex(index);
        }
        ApplyColorIndex(index);
    }

    public void ChangeStaffColor(Color newColor)
    {
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.SetColor(newColor);
            ApplyColorIndex(PlayerManager.Instance.ToData().colorIndex);
        }
        else
        {
            // fallback : determine index locally
            ApplyColorByColor(newColor);
        }
    }

    private void ApplyColorIndex(int index)
    {
        if (staffMeshFilter == null) staffMeshFilter = GetComponent<MeshFilter>();

        switch (index)
        {
            case 0:
                staffMeshFilter.mesh = redStaffMesh;
                break;
            case 1:
                staffMeshFilter.mesh = greenStaffMesh;
                break;
            case 2:
                staffMeshFilter.mesh = blueStaffMesh;
                break;
            default:
                break;
        }
    }

    private void ApplyColorByColor(Color c)
    {
        if (IsRedColor(c)) ApplyColorIndex(0);
        else if (IsGreenColor(c)) ApplyColorIndex(1);
        else if (IsBlueColor(c)) ApplyColorIndex(2);
    }

    //public void ChangeStaffColor(Color newColor)
    //{
    //    if (staffMeshFilter == null) return;

    //    if (IsGreenColor(newColor))
    //    {
    //        staffMeshFilter.mesh = greenStaffMesh;
    //    }
    //    else if (IsBlueColor(newColor))
    //    {
    //        staffMeshFilter.mesh = blueStaffMesh;
    //    }
    //    else if (IsRedColor(newColor))
    //    {
    //        staffMeshFilter.mesh = redStaffMesh;
    //    }
    //}

    private bool IsRedColor(Color c)
    {
        return c.r > 0.8f && c.g < 0.2f && c.b < 0.2f;
    }

    private bool IsGreenColor(Color c)
    {
        return c.r < 0.2f && c.g > 0.8f && c.b < 0.2f;
    }

    private bool IsBlueColor(Color c)
    {
        return c.r < 0.2f && c.g < 0.2f && c.b > 0.8f;
    }
}
