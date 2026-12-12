using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class ShellGameController : MonoBehaviour
{
    public enum State { Betting, ShowingBall, Shuffling, PlayerTurn, Resolving, GameOver }
    public State currentState = State.Betting;

    [Header("Actors & Objects")]
    public Transform[] slots;           // 3 poziții fixe pe masă
    public ShellCup[] cups;             // Cele 3 pahare
    public Transform ball;
    public SpriteRenderer dealerSprite; // Sprite-ul dealerului (opțional pentru schimbare expresie/culoare)

    [Header("Game Settings")]
    public int playerCredits = 500;
    private int currentBet = 0;
    private int roundNumber = 1;
    private int winningCupIndex = 1;
    private bool dealerCheatedThisRound = false;

    [Header("UI")]
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI betText;
    public TextMeshProUGUI dealerDialogueText;
    public Button startButton;
    public Button catchCheatButton;

    private void Start()
    {
        catchCheatButton.gameObject.SetActive(false);
        UpdateUI();
        Say("Pune miza pe masă și hai să vedem cât de ager ești.");
    }

    private void Update()
    {
        // Slow-motion (Focus) când playerul ține apăsat Click Dreapta sau Left Shift
        if (currentState == State.Shuffling)
        {
            bool focusHeld = (Mouse.current != null && Mouse.current.rightButton.isPressed) ||
                             (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed);
            Time.timeScale = focusHeld ? 0.4f : 1f;
        }
        else
        {
            Time.timeScale = 1f;
        }

        // Acuzare rapidă din Spacebar
        if (catchCheatButton.gameObject.activeSelf && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CatchDealerCheating();
        }
    }

    public void PlaceBet(int amount)
    {
        if (currentState != State.Betting || playerCredits < amount) return;
        playerCredits -= amount;
        currentBet += amount;
        UpdateUI();
    }

    public void ResetBet()
    {
        if (currentState != State.Betting) return;
        playerCredits += currentBet;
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
        catchCheatButton.gameObject.SetActive(false);

        // Escaladare dificultate pe runde
        int swaps = roundNumber == 1 ? 5 : (roundNumber == 2 ? 9 : 12);
        float swapSpeed = roundNumber == 1 ? 0.45f : (roundNumber == 2 ? 0.30f : 0.22f);
        dealerCheatedThisRound = (roundNumber >= 3); // La runda 3 dealerul trișează

        // 1. Paharul din mijloc se ridică și arată mingea
        winningCupIndex = 1;
        ball.position = slots[winningCupIndex].position;
        ball.gameObject.SetActive(true);

        yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(1.2f, 12f, 0.25f));
        Say("Uită-te bine. Mingea e aici.");
        yield return new WaitForSeconds(0.9f);

        yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(0f, 0f, 0.2f));
        ball.gameObject.SetActive(false);

        // 2. Amestecarea paharelor
        currentState = State.Shuffling;
        Say("Urmărește paharele... (Ține Click Dreapta pentru Focus)");

        for (int i = 0; i < swaps; i++)
        {
            int idxA = Random.Range(0, 3);
            int idxB = (idxA + Random.Range(1, 3)) % 3;

            // La ultima mutare din Runda 3, mingea dispare subtil (dealerul o sustrage)
            if (dealerCheatedThisRound && i == swaps - 1)
            {
                winningCupIndex = -1;
            }

            yield return StartCoroutine(SwapCups(idxA, idxB, swapSpeed));
        }

        // 3. Rândul playerului
        currentState = State.PlayerTurn;
        if (dealerCheatedThisRound)
        {
            catchCheatButton.gameObject.SetActive(true);
            Say("Alege un pahar... dacă crezi că știi unde e.");
        }
        else
        {
            Say("Alege un pahar.");
        }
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
        catchCheatButton.gameObject.SetActive(false);
        StartCoroutine(PlayerRevealSequence(selectedCup));
    }

    private IEnumerator PlayerRevealSequence(ShellCup selectedCup)
    {
        currentState = State.Resolving;
        int pickedIndex = System.Array.IndexOf(cups, selectedCup);

        if (winningCupIndex != -1)
        {
            ball.position = slots[winningCupIndex].position;
            ball.gameObject.SetActive(true);
        }

        yield return StartCoroutine(selectedCup.MoveAndTilt(1.2f, -12f, 0.25f));

        if (pickedIndex == winningCupIndex)
        {
            playerCredits += currentBet * 2;
            roundNumber++;
            Say("Ai nimerit-o. Dublu la miza ta.");
        }
        else
        {
            Say(dealerCheatedThisRound ? "Ghinion... se pare că nu e aici." : "Greșit. Mingea era dincolo.");
            if (winningCupIndex != -1)
            {
                yield return new WaitForSeconds(0.3f);
                yield return StartCoroutine(cups[winningCupIndex].MoveAndTilt(1.2f, 12f, 0.25f));
            }
        }

        yield return new WaitForSeconds(1.5f);

        // Resetare pahare
        for (int i = 0; i < cups.Length; i++)
        {
            cups[i].transform.position = slots[i].position;
            cups[i].transform.rotation = Quaternion.identity;
        }
        ball.gameObject.SetActive(false);

        currentBet = 0;
        UpdateUI();

        if (playerCredits <= 0)
        {
            currentState = State.GameOver;
            Say("Nu mai ai credite. Joc încheiat.");
        }
        else
        {
            currentState = State.Betting;
            startButton.interactable = true;
        }
    }

    public void CatchDealerCheating()
    {
        if (currentState != State.PlayerTurn) return;
        catchCheatButton.gameObject.SetActive(false);
        StartCoroutine(CatchCheatSequence());
    }

    private IEnumerator CatchCheatSequence()
    {
        currentState = State.GameOver;

        // Ridică toate cele 3 pahare simultan ca să dovedească faptul că masa e goală
        foreach (var cup in cups)
        {
            StartCoroutine(cup.MoveAndTilt(1.2f, 0f, 0.25f));
        }
        yield return new WaitForSeconds(0.4f);

        // Mingea reapare aruncată pe centrul mesei de către dealer
        ball.position = slots[1].position;
        ball.gameObject.SetActive(true);

        playerCredits += currentBet * 3;
        currentBet = 0;
        UpdateUI();

        Say("M-ai prins... Ochi ageri. Ia-ți banii și premiul, am încheiat aici.");
    }

    private void UpdateUI()
    {
        if (creditsText) creditsText.text = $"Credite: {playerCredits}";
        if (betText) betText.text = $"Miză: {currentBet}";
    }

    private void Say(string message)
    {
        if (dealerDialogueText) dealerDialogueText.text = message;
    }
}