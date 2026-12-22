using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RhythmGameManager : MonoBehaviour
{
    [System.Serializable]
    public class BeatNote
    {
        public float time;
        public int direction;
    }

    [Header("Музыка и префабы")]
    public AudioSource musicSource;
    public GameObject[] notePrefabs = new GameObject[4];

    [Header("UI и Зона попадания")]
    public HitZoneArrow[] targetArrows = new HitZoneArrow[4];
    public Slider progressSlider;
    public EndGameUI endGameUI;

    [Header("Настройки полета")]
    public float noteSpeed = 5f;
    public float hitZoneY = 4f;
    public float spawnY = -6f;
    public float hitWindow = 0.8f;

    [Header("Позиции колонок")]
    public float[] playerColumnX = new float[4] { 2f, 3.5f, 5f, 6.73f };
    public float[] demoColumnX = new float[4] { -6.5f, -5f, -3.5f, -2f };

    [Header("БИТМАП")]
    public List<BeatNote> beatmap = new List<BeatNote>();

    private int totalPlayerNotes = 0;
    private int hitNotesCount = 0;
    public bool isGameWon = false;

    private List<RhythmNote> activeNotes = new List<RhythmNote>();
    private float timeToTravel;
    private int nextNoteIndex = 0;

    private int currentPass = 0;
    private bool isSongFinished = false;
    private bool isMusicPaused = false;

    void Start()
    {
        if (this == null) return;

        float distance = hitZoneY - spawnY;
        timeToTravel = distance / noteSpeed;

        totalPlayerNotes = beatmap != null ? beatmap.Count : 0;

        if (progressSlider != null && progressSlider.gameObject != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value = 0f;
        }

        if (musicSource != null && musicSource.clip != null)
        {
            float savedMusicVolume = PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f;
            musicSource.volume = savedMusicVolume;
            musicSource.loop = false;
            if (!musicSource.isPlaying) musicSource.Play();
        }

        Debug.Log("<color=cyan>Слушай ритм...</color>");
    }

    void Update()
    {
        if (this == null || isSongFinished) return;
        if (musicSource == null || musicSource.clip == null) return;

        if (Time.timeScale == 0f)
        {
            if (!isMusicPaused && musicSource != null && musicSource.isPlaying)
            {
                musicSource.Pause();
                isMusicPaused = true;
            }
            return;
        }
        else if (isMusicPaused)
        {
            if (musicSource != null) musicSource.UnPause();
            isMusicPaused = false;
        }

        if (Keyboard.current == null) return;

        if (currentPass == 1)
        {
            if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) CheckHit(0);
            if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame) CheckHit(1);
            if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame) CheckHit(2);
            if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame) CheckHit(3);
        }

        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            var note = activeNotes[i];
            if (note == null) continue;

            if (note.isPlayerNote && !note.isHit && !note.isMissed && note.transform.position.y > hitZoneY + hitWindow)
            {
                note.isMissed = true;
                Debug.Log("<color=red>MISS!</color>");
                UpdateProgressUI();
            }
        }

        if (musicSource != null && musicSource.clip != null && musicSource.time >= musicSource.clip.length - 0.1f)
        {
            currentPass++;

            if (currentPass == 1)
            {
                nextNoteIndex = 0;
                ClearNotes();
                if (musicSource != null)
                {
                    musicSource.time = 0f;
                    musicSource.Play();
                }
                Debug.Log("<color=yellow>Твой черед!</color>");
            }
            else if (currentPass >= 2)
            {
                isSongFinished = true;
                if (musicSource != null) musicSource.Stop();
                ClearNotes();
                CheckWinCondition();
            }
        }

        SpawnNotesByTime();
    }

    void SpawnNotesByTime()
    {
        if (this == null || musicSource == null || !musicSource.isPlaying) return;
        if (beatmap == null) return;

        while (nextNoteIndex < beatmap.Count)
        {
            BeatNote currentNote = beatmap[nextNoteIndex];
            if (currentNote == null) { nextNoteIndex++; continue; }

            if (musicSource.time >= (currentNote.time - timeToTravel))
            {
                bool isPlayerNote = (currentPass == 1);
                SpawnNote(currentNote.direction, isPlayerNote);
                nextNoteIndex++;
            }
            else
            {
                break;
            }
        }
    }

    void CheckHit(int direction)
    {
        if (this == null || isSongFinished) return;

        RhythmNote closestNote = null;
        float closestDistance = float.MaxValue;

        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            var note = activeNotes[i];
            if (note != null && note.isPlayerNote && !note.isHit && !note.isMissed && note.direction == direction)
            {
                float distance = Mathf.Abs(note.transform.position.y - hitZoneY);
                if (distance < hitWindow && distance < closestDistance)
                {
                    closestNote = note;
                    closestDistance = distance;
                }
            }
        }

        if (closestNote != null)
        {
            closestNote.isHit = true;
            activeNotes.Remove(closestNote);
            if (closestNote.gameObject != null) Destroy(closestNote.gameObject);

            if (targetArrows != null && direction >= 0 && direction < targetArrows.Length)
            {
                HitZoneArrow arrow = targetArrows[direction];
                if (arrow != null && arrow.gameObject != null && arrow.gameObject.activeInHierarchy)
                {
                    arrow.TriggerHit();
                }
            }

            hitNotesCount++;
            UpdateProgressUI();

            if (closestDistance < 0.2f) Debug.Log("<color=green>PERFECT!</color>");
            else if (closestDistance < 0.5f) Debug.Log("<color=yellow>GOOD!</color>");
            else Debug.Log("<color=orange>BAD!</color>");
        }
    }

    void UpdateProgressUI()
    {
        if (this == null || isSongFinished) return;
        if (progressSlider == null || progressSlider.gameObject == null) return;
        if (totalPlayerNotes <= 0) return;

        float progress = (float)hitNotesCount / totalPlayerNotes;
        progressSlider.value = progress;
    }

    void CheckWinCondition()
    {
        if (this == null || endGameUI == null || endGameUI.gameObject == null) return;
        if (totalPlayerNotes <= 0) return;

        float scorePercentage = (float)hitNotesCount / totalPlayerNotes;

        if (scorePercentage >= 0.6f)
        {
            isGameWon = true;
            Debug.Log($"<color=green>ПОБЕДА! Вы набрали {(scorePercentage * 100):0}%</color>");
            endGameUI.SetupEndScreen(true);
        }
        else
        {
            isGameWon = false;
            Debug.Log($"<color=red>ПОРАЖЕНИЕ. Вы набрали всего {(scorePercentage * 100):0}%</color>");
            endGameUI.SetupEndScreen(false);
        }
    }

    void ClearNotes()
    {
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            var n = activeNotes[i];
            if (n != null && n.gameObject != null) Destroy(n.gameObject);
        }
        activeNotes.Clear();
    }

    void SpawnNote(int direction, bool isPlayer)
    {
        if (this == null || isSongFinished) return;
        if (notePrefabs == null || direction < 0 || direction >= notePrefabs.Length || notePrefabs[direction] == null) return;
        if (playerColumnX == null || demoColumnX == null) return;
        if (direction >= playerColumnX.Length || direction >= demoColumnX.Length) return;

        float targetX = isPlayer ? playerColumnX[direction] : demoColumnX[direction];
        Vector3 spawnPos = new Vector3(targetX, spawnY, 0);

        float angle = 0f;
        if (direction == 0) angle = -90f;
        if (direction == 1) angle = 90f;
        if (direction == 2) angle = 0f;
        if (direction == 3) angle = 180f;

        Quaternion spawnRotation = Quaternion.Euler(0, 0, angle);
        GameObject newNote = Instantiate(notePrefabs[direction], spawnPos, spawnRotation);

        RhythmNote noteScript = newNote.GetComponent<RhythmNote>();
        if (noteScript == null)
        {
            Destroy(newNote);
            return;
        }

        noteScript.direction = direction;
        noteScript.speed = noteSpeed;
        noteScript.isPlayerNote = isPlayer;

        activeNotes.Add(noteScript);
    }

    private void OnDestroy()
    {
        ClearNotes();
        if (musicSource != null) musicSource.Stop();
    }
}