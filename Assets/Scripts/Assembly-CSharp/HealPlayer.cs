using UnityEngine;

public class HealPlayer : MonoBehaviour
{
	public int healAmount = 20;

	public Transform healAudio;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.GetComponent<PlayerBattleMechanics>().playerHealth.health += healAmount;
			if (other.GetComponent<PlayerBattleMechanics>().playerHealth.health > 100)
			{
				other.GetComponent<PlayerBattleMechanics>().playerHealth.health = 100;
			}
			if (healAudio != null)
			{
				Object.Instantiate(healAudio, base.transform.position, base.transform.rotation);
			}
			Object.Destroy(base.gameObject);
		}
	}
}
