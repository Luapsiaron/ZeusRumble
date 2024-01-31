using UnityEngine;
using Mirror;

public class PlayerSetup : NetworkBehaviour
{
    [SerializeField]
    Behaviour[] componentsToDisable;

    private Camera sceneCamera;

    private void Start()
    {
        if (!isLocalPlayer)
        {
            // On boucle sur les composants renseignés et les désactiver si c'est pas notre joueur
            for (int i = 0; i < componentsToDisable.Length; i++)
            {
                componentsToDisable[i].enabled = false;
            }
        }
        else
        {
            sceneCamera = Camera.main;
            if (sceneCamera != null)
            {
                sceneCamera.gameObject.SetActive(false);
            }
        }
    }
    /*
    public override void OnStartServer()
    {
        // Appelle la méthode OnStartServer de la classe de base (NetworkBehaviour)
        base.OnStartServer();

        // Votre propre logique liée au démarrage côté serveur
    }

    public override void OnStartLocalPlayer()
    {
        // Appelle la méthode OnStartLocalPlayer de la classe de base (NetworkBehaviour)
        base.OnStartLocalPlayer();

        // Demande automatiquement l'autorité pour le joueur local
        RequestAuthority();
    }

    void RequestAuthority()
    {
        // Demande automatiquement l'autorité pour cet objet
        if (authority)
        {
            // Seule la méthode locale du joueur local peut demander l'autorité
            NetworkIdentity networkIdentity = GetComponent<NetworkIdentity>();
            networkIdentity.AssignClientAuthority(connectionToClient);
        }
    }
    
    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        if (!authority)
        {
            NetworkIdentity networkIdentity = GetComponent<NetworkIdentity>();
            networkIdentity.AssignClientAuthority(connectionToClient);
        }
    }
    */

    private void OnDisable()
    {
        if (sceneCamera != null)
        {
            sceneCamera.gameObject.SetActive(true);
        }
    }
}
