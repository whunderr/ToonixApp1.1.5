using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
	public int Qual_Musica_Inicial;

	public AudioClip[] Musicas = new AudioClip[4];

	public AudioClip[] SFXs = new AudioClip[4];

	public AudioSource srcMusicas;

	public AudioSource srcSFX;

	public int idxMusics = 1;

	private void Start()
	{
		changeMusic(Qual_Musica_Inicial);
	}

	private void Update()
	{
		if (Input.GetKeyDown("n"))
		{
			idxMusics++;
			if (idxMusics < 4)
			{
				changeMusic(idxMusics);
			}
			else
			{
				idxMusics = 0;
				changeMusic(idxMusics);
			}
		}
		if (!srcMusicas.isPlaying)
		{
			changeMusic(idxMusics);
		}
	}

	public void changeMusic(int numeroMusica)
	{
		idxMusics = numeroMusica;
		srcMusicas.clip = Musicas[numeroMusica];
		srcMusicas.Play();
	}

	public void changeSFX(int numeroSFX)
	{
	}

	public void changeSFX(string nomeSom)
	{
		for (int i = 0; i < SFXs.Length; i++)
		{
			if (SFXs[i].name == "nomeSom")
			{
				srcSFX.clip = SFXs[i];
				srcSFX.Play();
			}
		}
	}
}
