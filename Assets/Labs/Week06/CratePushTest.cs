using System.Collections;
using System.Text;
using UnityEngine;

// Week 6 Task 4 measurement helper. Drives the Player straight into each crate at
// the controller's own moveSpeed (the same velocity ThirdPersonController applies
// while W is held) and records how far each crate actually moved.
public class CratePushTest : MonoBehaviour
{
    public Rigidbody player;
    public Rigidbody[] crates;
    public float pushSeconds = 1.5f;
    public float speed = 5f;

    [ContextMenu("Run push test")]
    public void Run() { StartCoroutine(RunRoutine()); }

    IEnumerator RunRoutine()
    {
        var controller = player.GetComponent<ThirdPersonController>();
        if (controller) controller.enabled = false;
        var sb = new StringBuilder("Object,Mass_kg,Displacement_m,PlayerSpeedDuringContact_mps\n");
        foreach (var crate in crates)
        {
            Vector3 dir = crate.position - player.position; dir.y = 0f; dir.Normalize();
            player.position = crate.position - dir * 2.0f + Vector3.up * (player.position.y - crate.position.y);
            player.linearVelocity = Vector3.zero;
            yield return new WaitForFixedUpdate();
            Vector3 start = crate.position;
            float t = 0f, contactSpeed = 0f; int samples = 0;
            while (t < pushSeconds)
            {
                player.linearVelocity = new Vector3(dir.x * speed, player.linearVelocity.y, dir.z * speed);
                yield return new WaitForFixedUpdate();
                t += Time.fixedDeltaTime;
                if (t > 0.5f) { contactSpeed += new Vector3(player.linearVelocity.x, 0, player.linearVelocity.z).magnitude; samples++; }
            }
            player.linearVelocity = Vector3.zero;
            yield return new WaitForSeconds(1.0f);
            float moved = Vector3.Distance(new Vector3(start.x, 0, start.z), new Vector3(crate.position.x, 0, crate.position.z));
            sb.AppendLine($"{crate.name},{crate.mass},{moved:F2},{(samples > 0 ? contactSpeed / samples : 0):F2}");
        }
        if (controller) controller.enabled = true;
        Debug.Log("CRATE_PUSH_RESULTS\n" + sb);
        System.IO.File.WriteAllText("Week6_CratePush.csv", sb.ToString());
    }
}
