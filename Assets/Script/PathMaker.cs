using UnityEngine;

public class PathMaker : MonoBehaviour
{
    public Transform[] points;
    public GameObject pathPiece;
    public float spacing = 1f;

    [ContextMenu("Make Path")]
    void MakePath()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        for (int s = 0; s < points.Length - 1; s++)
        {
            Vector3 a = points[s].position;
            Vector3 b = points[s + 1].position;
            a.y = 0; b.y = 0;
            Vector3 dir = b - a;
            int count = Mathf.CeilToInt(dir.magnitude / spacing);
            if (count == 0) continue;
            Quaternion look = Quaternion.LookRotation(dir);

            for (int i = 0; i < count; i++)
            {
                Vector3 p = a + dir * i / count;
                RaycastHit[] hits = Physics.RaycastAll(p + Vector3.up * 100f, Vector3.down, 200f);
                if (hits.Length == 0) continue;
                float lowest = hits[0].point.y;
                foreach (var h in hits)
                    if (h.point.y < lowest) lowest = h.point.y;
                p.y = lowest + 0.02f;
                Instantiate(pathPiece, p, look, transform);
            }
        }
    }
}