using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSheet : MonoBehaviour
{
    [SerializeField] int PosXMin = -312;
    [SerializeField] int PosXMax = 325;

    [SerializeField] int PosYMax = 73;
    [SerializeField] int PosYMin = -60;

    [SerializeField] Image notePopUpImagePrefab;

    readonly List<SheetNoteBinding> notes = new List<SheetNoteBinding>();
    readonly Dictionary<DailyMusicNoteType, NoteSpritePair> noteSprites = new Dictionary<DailyMusicNoteType, NoteSpritePair>();
    Image runtimeNotePrefab;
    float flashInterval = 0.08f;
    int answerNoteCount;

    void Awake()
    {
        ResetNotes();
    }

    void OnValidate()
    {
        PosXMax = Mathf.Max(PosXMax, PosXMin);
        PosYMax = Mathf.Max(PosYMax, PosYMin);
    }

    public void SetNoteSprites(
        Sprite do1,
        Sprite do2,
        Sprite re1,
        Sprite re2,
        Sprite mi1,
        Sprite mi2,
        Sprite fa1,
        Sprite fa2,
        Sprite sol1,
        Sprite sol2,
        Sprite la1,
        Sprite la2,
        Sprite xi1,
        Sprite xi2,
        Sprite do21,
        Sprite do22)
    {
        noteSprites.Clear();
        noteSprites[DailyMusicNoteType.@do] = new NoteSpritePair(do1, do2);
        noteSprites[DailyMusicNoteType.re] = new NoteSpritePair(re1, re2);
        noteSprites[DailyMusicNoteType.mi] = new NoteSpritePair(mi1, mi2);
        noteSprites[DailyMusicNoteType.fa] = new NoteSpritePair(fa1, fa2);
        noteSprites[DailyMusicNoteType.so] = new NoteSpritePair(sol1, sol2);
        noteSprites[DailyMusicNoteType.la] = new NoteSpritePair(la1, la2);
        noteSprites[DailyMusicNoteType.xi] = new NoteSpritePair(xi1, xi2);
        noteSprites[DailyMusicNoteType.do2] = new NoteSpritePair(do21, do22);
    }

    public void PrepareNotes(IReadOnlyList<DailyMusicNoteType> answer, Image prefab, float interval)
    {
        ResetNotes();
        answerNoteCount = answer != null ? answer.Count : 0;
        runtimeNotePrefab = prefab != null ? prefab : notePopUpImagePrefab;
        flashInterval = interval;
    }

    public void ResetNotes()
    {
        foreach (SheetNoteBinding note in notes)
        {
            if (note != null)
            {
                note.Stop(this);
            }
        }

        notes.Clear();
        answerNoteCount = 0;
    }

    public void ShowNote(int index, DailyMusicNoteType noteType)
    {
        if (index < 0 || answerNoteCount <= 0)
        {
            return;
        }

        while (notes.Count <= index)
        {
            notes.Add(null);
        }

        if (notes[index] != null)
        {
            notes[index].Stop(this);
        }

        Image note = CreateNoteImage();
        RectTransform rectTransform = note.rectTransform;
        rectTransform.anchoredPosition = new Vector2(GetNoteX(index), GetNoteY(noteType));
        note.enabled = true;

        NoteSpritePair sprites = GetSprites(noteType);
        SheetNoteBinding binding = new SheetNoteBinding(note, sprites.Sprite1, sprites.Sprite2);
        notes[index] = binding;
        binding.Start(this, flashInterval);
    }

    Image CreateNoteImage()
    {
        Image noteImage;

        if (runtimeNotePrefab != null)
        {
            noteImage = Instantiate(runtimeNotePrefab, transform);
        }
        else
        {
            GameObject noteObject = new GameObject("Music Sheet Note", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            noteObject.transform.SetParent(transform, false);
            noteImage = noteObject.GetComponent<Image>();
            noteImage.rectTransform.sizeDelta = new Vector2(60f, 60f);
        }

        noteImage.color = Color.white;
        return noteImage;
    }

    float GetNoteX(int noteIndex)
    {
        if (answerNoteCount <= 1)
        {
            return (PosXMin + PosXMax) * 0.5f;
        }

        return Mathf.Lerp(PosXMin, PosXMax, noteIndex / (answerNoteCount - 1f));
    }

    float GetNoteY(DailyMusicNoteType noteType)
    {
        int noteIndex = Mathf.Clamp((int)noteType, 0, 7);
        return Mathf.Lerp(PosYMin, PosYMax, noteIndex / 7f);
    }

    NoteSpritePair GetSprites(DailyMusicNoteType noteType)
    {
        if (noteSprites.TryGetValue(noteType, out NoteSpritePair sprites))
        {
            return sprites;
        }

        return new NoteSpritePair(null, null);
    }

    sealed class SheetNoteBinding
    {
        readonly Image image;
        readonly Sprite sprite1;
        readonly Sprite sprite2;
        Coroutine flashRoutine;

        public SheetNoteBinding(Image image, Sprite sprite1, Sprite sprite2)
        {
            this.image = image;
            this.sprite1 = sprite1;
            this.sprite2 = sprite2;
        }

        public void Start(MonoBehaviour owner, float interval)
        {
            if (image == null)
            {
                return;
            }

            image.sprite = sprite1;

            if (sprite1 != null && sprite2 != null)
            {
                flashRoutine = owner.StartCoroutine(Flash(interval));
            }
        }

        public void Stop(MonoBehaviour owner)
        {
            if (flashRoutine != null)
            {
                owner.StopCoroutine(flashRoutine);
                flashRoutine = null;
            }

            if (image != null)
            {
                Destroy(image.gameObject);
            }
        }

        IEnumerator Flash(float interval)
        {
            WaitForSeconds wait = new WaitForSeconds(interval);
            bool useFirstSprite = false;

            while (true)
            {
                image.sprite = useFirstSprite ? sprite1 : sprite2;
                useFirstSprite = !useFirstSprite;
                yield return wait;
            }
        }
    }

    struct NoteSpritePair
    {
        public Sprite Sprite1 { get; }
        public Sprite Sprite2 { get; }

        public NoteSpritePair(Sprite sprite1, Sprite sprite2)
        {
            Sprite1 = sprite1;
            Sprite2 = sprite2;
        }
    }
}
