using System.Collections.Generic;
using UnityEngine;

public class ArenaExtra : MonoBehaviour
{
    public float spinSpeed = 60f;
    public float launchForce = 9f;

    private readonly List<Rigidbody> spinners = new List<Rigidbody>();
    private readonly List<Vector3> pads = new List<Vector3>();
    private Rigidbody player;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Rigidbody>();

        GameObject ground = GameObject.Find("Ground");
        if (ground != null)
            ground.GetComponent<Renderer>().material.color = new Color(0.15f, 0.2f, 0.35f);

        // Dua palang berputar
        AddSpinner(new Vector3(-6f, 0.4f, 0f), Color.red);
        AddSpinner(new Vector3(6f, 0.4f, 0f), Color.magenta);

        // Empat balok warna-warni di sudut arena
        MakeBox(new Vector3(-7f, 0.5f, 7f), Vector3.one, Color.yellow);
        MakeBox(new Vector3(7f, 0.5f, 7f), Vector3.one, Color.green);
        MakeBox(new Vector3(-7f, 0.5f, -7f), Vector3.one, Color.cyan);
        MakeBox(new Vector3(7f, 0.5f, -7f), Vector3.one, new Color(1f, 0.5f, 0f));

        // Dua jump pad
        AddPad(new Vector3(0f, 0.03f, 7f));
        AddPad(new Vector3(0f, 0.03f, -7f));
    }

    GameObject MakeBox(Vector3 position, Vector3 size, Color color)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.transform.position = position;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().material.color = color;
        return box;
    }

    void AddSpinner(Vector3 position, Color color)
    {
        Rigidbody rb = MakeBox(position, new Vector3(3f, 0.5f, 0.4f), color).AddComponent<Rigidbody>();
        rb.isKinematic = true;
        spinners.Add(rb);
    }

    void AddPad(Vector3 position)
    {
        GameObject pad = MakeBox(position, new Vector3(2f, 0.05f, 2f), Color.white);
        Destroy(pad.GetComponent<Collider>());
        pads.Add(position);
    }

    void FixedUpdate()
    {
        foreach (Rigidbody rb in spinners)
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, spinSpeed * Time.fixedDeltaTime, 0f));

        foreach (Vector3 pad in pads)
        {
            Vector3 p = player.position;
            if (Mathf.Abs(p.x - pad.x) < 1f && Mathf.Abs(p.z - pad.z) < 1f && p.y < 0.7f)
                player.linearVelocity = new Vector3(player.linearVelocity.x, launchForce, player.linearVelocity.z);
        }
    }
}