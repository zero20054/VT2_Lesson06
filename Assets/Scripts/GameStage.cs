using UnityEngine;

/// <summary>
/// ゲームステージクラス
/// --------------------------------
/// </summary>
public class GameStage
{
    // === プロパティ ===
    public GameObject Shape { get; set; }
    public string Name { get; set; }

    private GameObject _shape;

    public GameObject GetShape()
    {
        return _shape;
    }
    public void SetShape(GameObject shape)
    {
        _shape = shape;
    }

    /// <summary>
    /// コンストラクタ
    /// --------------------------------
    /// インスタンス化する際に呼ばれるメンバー
    /// === 書き方 ===
    /// アクセス修飾子　クラス名（仮引数）{ 処理; }
    /// </summary>
    public GameStage(string objectName)
    {
        Debug.Log($"{objectName} を生成します。");

        // インスタンス名の設定
        Name = objectName;
    }

    public void Update()
    {
        Shape.transform.position += Vector3.right * Time.deltaTime;
    }


    /// <summary>
    /// 見た目を作る
    /// </summary>
    /// <returns></returns>
    public GameObject CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Plane);
        Shape.name = Name;

        return Shape;
    }
}
