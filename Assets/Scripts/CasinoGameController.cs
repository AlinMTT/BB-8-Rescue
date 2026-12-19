using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShellGameController : MonoBehaviour
{
    public enum State { Betting, ShowingBall, Shuffling, PlayerTurn, Resolving, GameOver }
    public State currentState = State.Betting;

    [Header("Currency Link")]
    public CasinoCurrencyAndTrade currency;

    [Header("Table Objects")]
    public Transform[] slots;       // 3 poziții fixe (Slot_0, Slot_1, Slot_2)
    public ShellCup[] cups;         // Cele 3 pahare (Cup_0, Cup_1, Cup_2)
    public Transform ball;

    [Header("Shuffle Settings")]
    public int shuffleCount = 8;
    public float shuffleSpeed = 0.35f; // Mai mic = mai rapid

    [Header("UI")]
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI betText;
    public TextMeshProUGUI dealerDialogueText;
    public Button startButton;

    private int currentBet = 0;
    private int winningCupIndex = 1;

    private void Start()
    {
        if (currency != null)
            currency.OnCreditsChanged += _ => UpdateUI();

        ball.gameObject.SetActive(false);
        UpdateUI();
        Say("Pune miza și apasă Start.");
    }

    public void PlaceBet(int amount)
    {
        if (currentState != State.Betting) return;
        if (!currency.SpendCredits(amount)) return;

        currentBet += amount;
        UpdateUI();
    }

    public void ResetBet()
    {
        if (currentState != State.Betting) return;
        currency.AddCredits(currentBet);
        currentBet = 0;
        UpdateUI();
    }

    public void StartRound()
    {
        if (currentState != State.Betting || currentBet <= 0) return;
        StartCoroutine(RoundSequence());
    }

    private IEnumerator RoundSequence()
    {
        currentState = State.ShowingBall;
        startButton.interactable = false;

        // 1. Alege paharul de start (mijloc = index 1) și arată mingea
        winningCupIndex = 1;
        ball.position = slots[winningCupIndex].position;
        ball.gameObject.SetActive(true);

        yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(1.2f, 12f, 0.25f));
        Say("Urmărește mingea.");
        yield return new WaitForSeconds(0.8f);

        yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(0f, 0f, 0.2f));
        ball.gameObject.SetActive(false);

        // 2. Amestecare curată (fără trișat)
        currentState = State.Shuffling;
        for (int i = 0; i < shuffleCount; i++)
        {
            int idxA = Random.Range(0, 3);
            int idxB = (idxA + Random.Range(1, 3)) % 3;
            yield return StartCoroutine(SwapCups(idxA, idxB, shuffleSpeed));
        }

        // 3. Rândul playerului
        currentState = State.PlayerTurn;
        Say("Unde este mingea?");
    }

    private IEnumerator SwapCups(int idxA, int idxB, float duration)
    {
        ShellCup cupA = cups[idxA];
        ShellCup cupB = cups[idxB];

        Vector3 startA = slots[idxA].position;
        Vector3 startB = slots[idxB].position;

        cupA.SetDepth(5, 1.08f); // Trece prin față
        cupB.SetDepth(3, 0.92f); // Trece prin spate

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            float arc = Mathf.Sin(t * Mathf.PI) * 0.5f;

            cupA.transform.position = Vector3.Lerp(startA, startB, t) + Vector3.down * arc;
            cupB.transform.position = Vector3.Lerp(startB, startA, t) + Vector3.up * arc;

            yield return null;
        }

        cupA.transform.position = startB;
        cupB.transform.position = startA;
        cupA.SetDepth(4, 1f);
        cupB.SetDepth(4, 1f);

        cups[idxA] = cupB;
        cups[idxB] = cupA;

        if (winningCupIndex == idxA) winningCupIndex = idxB;
        else if (winningCupIndex == idxB) winningCupIndex = idxA;
    }

    public void OnPlayerSelectCup(ShellCup selectedCup)
    {
        if (currentState != State.PlayerTurn) return;
        StartCoroutine(ResolvePick(selectedCup));
    }

    private IEnumerator ResolvePick(ShellCup selectedCup)
    {
        currentState = State.Resolving;
        int pickedIndex = System.Array.IndexOf(cups, selectedCup);

        ball.position = slots[winningCupIndex].position;
        ball.gameObject.SetActive(true);

        yield return StartCoroutine(selectedCup.MoveAndTilt(1.2f, -12f, 0.25f));

        if (pickedIndex == winningCupIndex)
        {
            currency.AddCredits(currentBet * 2);
            Say("Ai câștigat! Dublu la miză.");
        }
        else
        {
            Say("Greșit. Mingea era dincolo.");
            yield return new WaitForSeconds(0.3f);
            yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(1.2f, 12f, 0.25f));
        }

        yield return new WaitForSeconds(1.5f);

        // Resetare pahare la pozițiile fixe
        for (int i = 0; i < cups.Length; i++)
        {
            cups[i].transform.position = slots[i].position;
            cups[i].transform.rotation = Quaternion.identity;
        }
        ball.gameObject.SetActive(false);

        currentBet = 0;
        UpdateUI();

        if (currency.playerCredits <= 0)
        {
            currentState = State.GameOver;
            Say("Nu mai ai credite.");
        }
        else
        {
            currentState = State.Betting;
            startButton.interactable = true;
        }
    }

    private void UpdateUI()
    {
        if (creditsText && currency != null)
            creditsText.text = $"Credite: {currency.playerCredits}";
        if (betText)
            betText.text = $"Miză: {currentBet}";
    }

    private void Say(string message)
    {
        if (dealerDialogueText)
            dealerDialogueText.text = message;
    }
}