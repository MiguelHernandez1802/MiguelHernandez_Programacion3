using UnityEngine;

public class PlayerBuffs : MonoBehaviour
{
    private ObjectPooling sistemaPooling;
    private GameManager gameManager;
    private Movement scriptMovimiento;

    private void Start()
    {
        sistemaPooling = FindFirstObjectByType<ObjectPooling>();
        gameManager = FindFirstObjectByType<GameManager>();
        scriptMovimiento = GetComponent<Movement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "BuffVelocidad":
                if (scriptMovimiento != null)
                {
                    scriptMovimiento.AumentarVelocidad(2f);
                }
                if (sistemaPooling != null) sistemaPooling.ReturnToList(other.gameObject);
                break;

            case "BuffTiempo":
                if (gameManager != null)
                {
                    gameManager.AgregarTiempo(10f);
                }
                if (sistemaPooling != null) sistemaPooling.ReturnToList(other.gameObject);
                break;

            case "Ticket":
                if (gameManager != null)
                {
                    gameManager.RecolectarTicket();
                }
                if (sistemaPooling != null) sistemaPooling.ReturnToList(other.gameObject);
                break;
        }
    }
}