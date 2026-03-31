using UnityEngine;

public class CourseBuilder : MonoBehaviour
{
    public GameObject drone;
    public int checkpointCount = 7;
    public float courseLength = 150f;
    public int treeCount = 30;

    void Start()
    {
        BuildCourse();
    }

    void BuildCourse()
    {
        CreatePlatform(new Vector3(0, 0, 0), Color.green, "START");
        CreatePlatform(new Vector3(0, 0, courseLength), Color.red, "FINISH");

        for (int i = 0; i < checkpointCount; i++)
        {
            float z = courseLength * (i + 1f) / (checkpointCount + 1f);
            float x = Random.Range(-15f, 15f);
            float y = Random.Range(4f, 12f);
            CreateCheckpointRing(new Vector3(x, y, z), i);
        }

        for (int i = 0; i < treeCount; i++)
        {
            float x = Random.Range(-40f, 40f);
            float z = Random.Range(-10f, courseLength + 10f);
            CreateTree(new Vector3(x, 0, z));
        }
    }

    void CreatePlatform(Vector3 pos, Color color, string label)
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = label + "_Platform";
        platform.transform.position = pos + Vector3.up * 0.25f;
        platform.transform.localScale = new Vector3(8f, 0.5f, 8f);
        platform.GetComponent<Renderer>().material.color = color;

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = label + "_Pole";
        pole.transform.position = pos + Vector3.up * 2f;
        pole.transform.localScale = new Vector3(0.3f, 2f, 0.3f);
        pole.GetComponent<Renderer>().material.color = Color.gray;

        GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = label + "_Sign";
        sign.transform.position = pos + Vector3.up * 4.5f;
        sign.transform.localScale = new Vector3(4f, 1f, 0.2f);
        sign.GetComponent<Renderer>().material.color = color;
    }

    void CreateCheckpointRing(Vector3 pos, int index)
    {
        GameObject ringParent = new GameObject("Checkpoint_" + index);
        ringParent.transform.position = pos;

        int segments = 12;
        float radius = 3.5f;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            Vector3 segPos = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);

            GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            seg.transform.parent = ringParent.transform;
            seg.transform.localPosition = segPos;
            seg.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
            seg.transform.LookAt(ringParent.transform.position);
            seg.transform.Rotate(90f, 0f, 0f);
            seg.GetComponent<Renderer>().material.color = new Color(1f, 0.6f, 0f);
            Destroy(seg.GetComponent<Collider>());
        }

        SphereCollider col = ringParent.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = radius * 0.85f;

        CheckpointRing cp = ringParent.AddComponent<CheckpointRing>();
        cp.checkpointIndex = index;
    }

    void CreateTree(Vector3 pos)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.position = pos;

        float height = Random.Range(3f, 7f);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = Vector3.up * height * 0.5f;
        trunk.transform.localScale = new Vector3(0.4f, height * 0.5f, 0.4f);
        trunk.GetComponent<Renderer>().material.color = new Color(0.4f, 0.25f, 0.1f);

        GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.transform.parent = tree.transform;
        leaves.transform.localPosition = Vector3.up * (height + 1.5f);
        float leafSize = Random.Range(2f, 3.5f);
        leaves.transform.localScale = new Vector3(leafSize, leafSize * 1.2f, leafSize);
        leaves.GetComponent<Renderer>().material.color = new Color(
            Random.Range(0.1f, 0.3f),
            Random.Range(0.4f, 0.7f),
            Random.Range(0.1f, 0.2f)
        );
    }
}