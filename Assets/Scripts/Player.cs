using UnityEngine;

public class Player
{
    // === プロパティ ===
    public GameObject Shape { get; set; }
    public string Name { get; set; }

    public Player(string objectName)
    {
        Debug.Log($"{objectName} を生成します。");
        Name = objectName;
    }

    public void Update()
    {

    }

    /// <summary>
    /// 見た目を作る
    /// </summary>
    /// <returns></returns>
    public GameObject CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Shape.name = Name;
        Shape.AddComponent<Rigidbody>();

        return Shape;
    }

    /// <summary>
    /// データの破棄
    /// </summary>
    public void Death()
    {
        GameObject.Destroy(Shape.gameObject);
    }
}
