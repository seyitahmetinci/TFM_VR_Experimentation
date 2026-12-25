using UnityEngine;

public class ActivateObjectOnStart : MonoBehaviour
{
    void Start()
    {
        string objectName = PlayerPrefs.GetString("ObjectToActivate", "");
        string controllerName = PlayerPrefs.GetString("ControllerToActivate", "");

        // Switch on the version of the game (like V1_Basic_Version)
        if (!string.IsNullOrEmpty(objectName))
        {
            GameObject objToActivate = FindInScene(objectName);
            if (objToActivate != null)
            {
                objToActivate.SetActive(true);
                Debug.Log($"Activated object: {objectName}");
            }
            else
            {
                Debug.LogWarning($"Object not found: {objectName}");
            }
        }

        // Switch on one controller in particular, like Right Controller
        if (!string.IsNullOrEmpty(controllerName))
        {
            GameObject controllerToActivate = FindInScene(controllerName);
            if (controllerToActivate != null)
            {
                controllerToActivate.SetActive(true);
                Debug.Log($"Activated controller: {controllerName}");
            }
            else
            {
                Debug.LogWarning($"Controller not found: {controllerName}");
            }
        }
    }

    GameObject FindInScene(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.name == name && obj.transform.hideFlags == HideFlags.None && obj.scene.isLoaded)
            {
                return obj;
            }
        }

        return null;
    }
}
