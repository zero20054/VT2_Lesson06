using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameStage stage01;       // ゲームステージクラスのインスタンス
    public Player player01;         // プレイヤークラスのインスタンス

    void Start()
    {
        // ステージのクラスをインスタンス化
        stage01 = new GameStage("GameStage");
        stage01.CreateShape();

        // プレイヤーのクラスをインスタンス化
        player01 = new Player("Player01");
        player01.CreateShape();
    }

    void Update()
    {
        stage01.Update();
        player01.Update();
    }

    private void Oestroy()
    {
        stage01 = null;
        player01 = null;
    }
}
