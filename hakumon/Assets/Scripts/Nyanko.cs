using UnityEngine;
using UnityEngine.SceneManagement;

public class Nyanko : MonoBehaviour
{
    public Transform[] stagePoints;
    public string[] sceneNames;

    private int currentStage = 0;

    void Start()
    {
        transform.position = stagePoints[currentStage].position;
    }

    void Update()
    {
        // 現在選択中のポイントを常に追いかける
        transform.position = Vector3.Lerp(
            transform.position,
            stagePoints[currentStage].position,
            5f * Time.deltaTime
        );

        // Aキーで左
        if (Input.GetKeyDown(KeyCode.A))
        {
            currentStage--;

            if (currentStage < 0)
                currentStage = 0;
        }

        // Bキーで右
        if (Input.GetKeyDown(KeyCode.B))
        {
            currentStage++;

            if (currentStage >= stagePoints.Length)
                currentStage = stagePoints.Length - 1;
        }

        // Enterで決定
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene(sceneNames[currentStage]);
        }
    }
}