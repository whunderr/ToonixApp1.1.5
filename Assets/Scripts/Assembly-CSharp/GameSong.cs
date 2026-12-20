using UnityEngine;

public class GameSong : MonoBehaviour
{
	public float speed = 1f;

	private AudioSource[] sources;

	public AudioClip[] songs;

	private static GameSong instance;

	private int index = -1;

	private void Awake()
	{
		sources = base.gameObject.GetComponents<AudioSource>();
		if (sources.Length == 0)
		{
			Object.Destroy(base.gameObject);
			Object.Destroy(this);
			instance = null;
		}
		else
		{
			instance = this;
		}
	}

	private void Update()
	{
		for (int i = 0; i < sources.Length; i++)
		{
			float num = 0f;
			num = ((i != index) ? ((0f - Time.deltaTime) * speed) : (Time.deltaTime * speed));
			sources[i].volume += num;
			if (sources[i].volume <= 0f)
			{
				sources[i].Stop();
			}
		}
	}

	public static void PlaySound(int songIndex)
	{
		if (instance == null)
		{
			return;
		}
		if (songIndex < 0)
		{
			songIndex = 0;
		}
		else if (songIndex >= instance.songs.Length)
		{
			songIndex = instance.songs.Length - 1;
		}
		if (instance.songs[songIndex] == null)
		{
			return;
		}
		for (int i = 0; i < instance.sources.Length; i++)
		{
			AudioSource audioSource = instance.sources[i];
			if (audioSource.isPlaying)
			{
				if (audioSource.clip.name == instance.songs[songIndex].name)
				{
					instance.index = i;
					break;
				}
			}
			else
			{
				instance.index = i;
				audioSource.clip = instance.songs[songIndex];
				audioSource.volume = 0.1f;
				audioSource.loop = true;
				audioSource.Play();
			}
		}
	}

	public static void PlaySoundOnce(int songIndex)
	{
		if (instance == null)
		{
			return;
		}
		if (songIndex < 0)
		{
			songIndex = 0;
		}
		else if (songIndex >= instance.songs.Length)
		{
			songIndex = instance.songs.Length - 1;
		}
		if (instance.songs[songIndex] == null)
		{
			return;
		}
		for (int i = 0; i < instance.sources.Length; i++)
		{
			AudioSource audioSource = instance.sources[i];
			if (audioSource.isPlaying)
			{
				if (audioSource.clip.name == instance.songs[songIndex].name)
				{
					instance.index = i;
					break;
				}
			}
			else
			{
				instance.index = i;
				audioSource.clip = instance.songs[songIndex];
				audioSource.volume = 0.1f;
				audioSource.loop = false;
				audioSource.Play();
			}
		}
	}

	public static void FadeOutAll()
	{
		if (!(instance == null))
		{
			instance.index = -1;
		}
	}
}
