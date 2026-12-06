using UnityEngine;
using UnityEngine.UI;

public class PuzzleShower : MonoBehaviour
{
    [Header("Puzzle")]
    [SerializeField] private Puzzle[] puzzle;
    internal Puzzle currentPuzzle;

    // Childs
    private Canvas puzzleShowCanvas;
    private Image puzzleShowImage;

    // Puzzle Properties
    private Sprite puzzleImage;
    private string puzzleAnswer;

    void Awake()
    {
        puzzleShowCanvas = GetComponentInChildren<Canvas>();
        puzzleShowImage = puzzleShowCanvas.GetComponentInChildren<Image>();

        ChoiceRandomPuzzle();
        SetPuzzleProperties();
    }

    void ChoiceRandomPuzzle()
    {
        int randomIndex = Random.Range(0, puzzle.Length);
        currentPuzzle = puzzle[randomIndex];
    }

    void SetPuzzleProperties()
    {
        puzzleImage = currentPuzzle.image;
        puzzleAnswer = currentPuzzle.answer;

        puzzleShowImage.sprite = puzzleImage;
    }
}
