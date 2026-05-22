using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CutSceneController : MonoBehaviour
{
        public VideoPlayer videoPlayer;
        public string scene;
        public string videoName;

        void Start()
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.EnableAudioTrack(0, true);
            videoPlayer.SetTargetAudioSource(0, audioSource);

            // Define o caminho do vídeo dentro da pasta StreamingAssets
            string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, videoName);
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = videoPath;

            videoPlayer.errorReceived += OnVideoError;
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.loopPointReached += OnVideoFinished;

            videoPlayer.Prepare();
        }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            videoPlayer.enabled = false;
            SceneManager.LoadScene(scene);
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
        {
            vp.Play();
        }

        void OnVideoFinished(VideoPlayer vp)
        {
            vp.Stop();
            vp.targetTexture.Release();
            videoPlayer.enabled = false;
        // Troca para a cena da tela inicial quando o vídeo termina
        SceneManager.LoadScene(scene);
        }

        void OnVideoError(VideoPlayer vp, string message)
        {
            Debug.LogError("Erro ao reproduzir vídeo: " + message);
        }
    }


