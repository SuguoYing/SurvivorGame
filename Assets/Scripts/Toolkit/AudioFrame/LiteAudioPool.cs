using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolKit.AudioFramework
{
    public class LiteAudioPool
    {
        private List<AudioSource> _pool;

        public void FillPool(int poolSize, Transform parent)
        {
            if (_pool == null)
            {
                _pool = new List<AudioSource>();
            }

            if (poolSize <= 0 || _pool.Count >= poolSize)
            {
                return;
            }

            for (int i = 0; i < _pool.Count; i++)
            {
                if (_pool[i] != null)
                {
                    UnityEngine.Object.Destroy(_pool[i].gameObject);
                }
            }
            _pool.Clear();

            for (int i = 0; i < poolSize; i++)
            {
                var host = new GameObject("LiteAudioSource_" + i);
                SceneManager.MoveGameObjectToScene(host, parent.gameObject.scene);
                var source = host.AddComponent<AudioSource>();
                host.transform.SetParent(parent);
                host.SetActive(false);
                _pool.Add(source);
            }
        }

        public IEnumerator AutoDisableSource(float duration, AudioSource source, AudioClip clip, 
            bool doNotAutoRecycleIfNotDonePlaying, float playbackTime, float playbackDuration)
        {
            while (source.time == 0 && source.isPlaying)
            {
                yield return null;
            }

            float waitTime = playbackDuration > 0 ? playbackDuration : duration;
            yield return WaitForUnscaled(waitTime);

            if (source.clip != clip)
            {
                yield break;
            }

            if (doNotAutoRecycleIfNotDonePlaying)
            {
                float maxTime = playbackDuration > 0 ? playbackTime + playbackDuration : source.clip.length;
                while (source.time != 0 && source.time <= maxTime)
                {
                    yield return null;
                }
            }

            source.gameObject.SetActive(false);
        }

        public AudioSource GetAvailableSource(bool canExpand, Transform parent)
        {
            for (int i = 0; i < _pool.Count; i++)
            {
                if (_pool[i] != null && !_pool[i].gameObject.activeInHierarchy)
                {
                    _pool[i].gameObject.SetActive(true);
                    return _pool[i];
                }
            }

            if (canExpand)
            {
                var host = new GameObject("LiteAudioSource_" + _pool.Count);
                SceneManager.MoveGameObjectToScene(host, parent.gameObject.scene);
                var source = host.AddComponent<AudioSource>();
                host.transform.SetParent(parent);
                host.SetActive(true);
                _pool.Add(source);
                return source;
            }

            return null;
        }

        public bool FreeSound(AudioSource sourceToStop)
        {
            for (int i = 0; i < _pool.Count; i++)
            {
                if (_pool[i] == sourceToStop)
                {
                    sourceToStop.Stop();
                    sourceToStop.gameObject.SetActive(false);
                    return true;
                }
            }
            return false;
        }

        private IEnumerator WaitForUnscaled(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }
    }
}
