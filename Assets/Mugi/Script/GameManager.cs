using UnityEngine;
using TMPro;
using System.Diagnostics; // Stopwatch
using Debug = UnityEngine.Debug;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Config")]
    public int totalQuestions = 20;

    [Header("Difficulty Presets")]
    public ProblemGenerator.DifficultyProfile easy;
    public ProblemGenerator.DifficultyProfile normal;
    public ProblemGenerator.DifficultyProfile hard;
    public ProblemGenerator.DifficultyProfile custom; // Inspector�Ŏ��R�����p

    public enum Difficulty { Easy, Normal, Hard, Custom }
    public Difficulty difficulty = Difficulty.Easy;


    [Header("UI References")]
    public TMP_Text problemText;
    public TMP_Text progressText;
    public TMP_Text timerText;
    public TMP_Text feedbackText;
    public TMP_InputField answerInput;

    public GameObject resultPanel;
    public TMP_Text resultTimeText;
    public TMP_Text bestTimeText;

    [Header("UI Flow")]
    public ProblemUIController ui;

    [Header("Optional UI")]
    public TMP_Dropdown difficultyDropdown; // ����Ȃ犄�蓖��

    private int currentIndex;
    private ProblemGenerator.Problem current;
    private ProblemGenerator.Problem nextProblem;
    private Stopwatch stopwatch = new Stopwatch();

    private bool _booting;
    private int lastAnsweredId = -1;

    public AudioClip sound1;
    public AudioClip sound2;
    public AudioClip sound3;

    AudioSource audioSource;
    void Start()
    {
        //if (_booting) return;
        //_booting = true;

        if (resultPanel) resultPanel.SetActive(false);
        if (feedbackText) feedbackText.text = "";

        if (difficultyDropdown)
        {
            difficultyDropdown.SetValueWithoutNotify((int)difficulty);

            // Dropdown: 0:Easy,1:Normal,2:Hard,3:Custom
            difficultyDropdown.onValueChanged.RemoveListener(OnDifficultyChanged);
            difficultyDropdown.onValueChanged.AddListener(OnDifficultyChanged);
        }

        if (answerInput)
        {
            answerInput.text = "";
            answerInput.onSubmit.RemoveListener(OnSubmit);
            answerInput.onSubmit.AddListener(OnSubmit);

            // ���͎���sound1��炷���X�i�[�ǉ�
            answerInput.onValueChanged.RemoveListener(OnInputChanged);
            answerInput.onValueChanged.AddListener(OnInputChanged);

            Debug.Log("[GM] onSubmit listener attached");
        }
        //PrepareFirstProblems();
        //UpdateProblemTexts();
        //stopwatch.Start();

        audioSource = GetComponent<AudioSource>();

        NewGame();

        //_booting = false;
    }

    private void PrepareFirstProblems()
    {
        // �ŏ��� current / next ������
        current = ProblemGenerator.Generate(CurrentProfile());
        nextProblem = ProblemGenerator.Generate(CurrentProfile());
    }

    private void UpdateProblemTexts()
    {
        if (ui)
        {
            ui.SetCurrent(ToDisplay(current, showAnswer: false)); // "7�~3=?"
            ui.SetNext(ToDisplay(nextProblem, showAnswer: false)); // ���̃v���r���[
        }
        if (progressText) progressText.text = $"{currentIndex + 1}/{totalQuestions}";
        //if (problemText) problemText.text = $"{current.a} {OpSym(current.op)} {current.b} = ?";
        // �� problemText ��ʂɎg���Ă��Ȃ��Ȃ�����OK
    }

    public void OnDifficultyChanged(int idx)
    {
        difficulty = (Difficulty)Mathf.Clamp(idx, 0, 3);
        //NewGame();
    }

    public void NewGame()
    {
        // �A�ł⑽�d�N����e��
        if (stopwatch == null) stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Reset();

        lastAnsweredId = -1;
        currentIndex = 0;
        if (resultPanel) resultPanel.SetActive(false);
        if (feedbackText) feedbackText.text = "";
        if (timerText) timerText.text = "0.00s";

        // ������ current / next ��1�񂾂����
        var prof = CurrentProfile();
        current = ProblemGenerator.Generate(prof);
        nextProblem = ProblemGenerator.Generate(prof);

        if (answerInput != null)
        {
            answerInput.readOnly = false;
            answerInput.interactable = true;
            answerInput.text = "";
            answerInput.Select();
            answerInput.ActivateInputField();
            Debug.Log("[GM] Input activated");
        }

        // UI�֔��f�i�����ł͕\���̂݁B�X���C�h�͎g��Ȃ��j
        if (ui)
        {
            ui.SetCurrent(ToDisplay(current, false));
            ui.SetNext(ToDisplay(nextProblem, false));
        }
        if (progressText) progressText.text = $"{currentIndex + 1}/{totalQuestions}";

        stopwatch.Start();

        Debug.Log($"[NewGame] current='{ToDisplay(current, false)}'");
    }
    private ProblemGenerator.DifficultyProfile CurrentProfile()
    {
        return difficulty switch
        {
            Difficulty.Easy => easy,
            Difficulty.Normal => normal,
            Difficulty.Hard => hard,
            _ => custom
        };
    }
    private void NextProblem()
    {
        if (currentIndex >= totalQuestions)
        {
            Finish();
            return;
        }

        current = ProblemGenerator.Generate(CurrentProfile());

        //if (problemText) problemText.text = current.text;
        if (progressText) progressText.text = $"{currentIndex + 1}/{totalQuestions}";

        if (answerInput)
        {
            answerInput.text = "";
            answerInput.Select();
            answerInput.ActivateInputField();
        }
    }

    private void Finish()
    {
        stopwatch.Stop();
        float sec = (float)stopwatch.Elapsed.TotalSeconds;

        if (resultPanel) resultPanel.SetActive(true);
        if (resultTimeText) resultTimeText.text = $"{sec:F2}s";

        // ��Փx���ƂɃx�X�g�𕪂���i�����L�[�Փ˂������j
        string key = $"BestTime_{difficulty}";
        float best = PlayerPrefs.GetFloat(key, float.MaxValue);
        if (sec < best)
        {
            best = sec;
            PlayerPrefs.SetFloat(key, best);
            PlayerPrefs.Save();
        }
        if (bestTimeText) bestTimeText.text = (best < float.MaxValue) ? $"{best:F2}s" : "-";

        // �����ŃR���[�`���J�n
        StartCoroutine(FinishAndTransition());
    }

    // �V�����R���[�`����ǉ�
    private IEnumerator FinishAndTransition()
    {
        yield return new WaitForSeconds(2.0f); // 2�b�҂�

        // �V�[�������w�肵�đJ��
        SceneManager.LoadScene("ResultScene");
    }

    private void Update()
    {
        if (stopwatch.IsRunning && timerText)
        {
            timerText.text = $"{stopwatch.Elapsed.TotalSeconds:F2}s";
            //GManager.instance.stage4_score = 200 - (int)stopwatch.Elapsed.TotalSeconds; 
        }

        // �O�̂��� Return/KeypadEnter ���E���Ĕ���
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            //��(sound1)��炷
            //audioSource.PlayOneShot(sound1);
            CheckAnswer();
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("HomeWorkScene");
        }
    }

    private void OnSubmit(string _)
    {
        Debug.Log($"OK: {ToDisplay(current, true)} / UI={ui?.isActiveAndEnabled}");
        CheckAnswer();

    }

    private string ToDisplay(ProblemGenerator.Problem p, bool showAnswer)
    {
        return showAnswer
            ? $"{p.a} {OpSym(p.op)} {p.b} = {p.answer}"
            : $"{p.a} {OpSym(p.op)} {p.b} = ?";
    }

    private string OpSym(ProblemGenerator.Operation op)
    {
        return op == ProblemGenerator.Operation.Add ? "+"
             : op == ProblemGenerator.Operation.Sub ? "-"
             : op == ProblemGenerator.Operation.Mul ? "×" : "÷";
    }

    private void CheckAnswer()
    {
        if (answerInput == null) return;

        if (int.TryParse(answerInput.text, out int val))
        {
            if (val == current.answer)
            {
                if (feedbackText) feedbackText.text = "��";

                //��(sound2)��炷
                audioSource.PlayOneShot(sound2);

                // ---- �X���C�h�i�s ----
                string solved = ToDisplay(current, true);      // ����p "7�~3=21"
                var oldNext = nextProblem;                   // ���ꂪ����Current�ɂȂ�
                nextProblem = ProblemGenerator.Generate(CurrentProfile()); // �V����Next

                if (ui)
                    ui.PlayAdvance(
                        solvedDisplay: solved,
                        newCurrentDisp: ToDisplay(oldNext, false),
                        newNextDisp: ToDisplay(nextProblem, false)
                    );

                currentIndex++;
                current = oldNext;
                if (currentIndex >= totalQuestions)
                {
                    Finish();
                    return;
                }

                // ���͗��N���A������
                answerInput.text = "";
                answerInput.Select();
                answerInput.ActivateInputField();

                // �i�������X�V�i�e�L�X�g��UI���ō����ւ��Ă���j
                if (progressText) progressText.text = $"{currentIndex + 1}/{totalQuestions}";
            }
            else
            {
                //��(sound3)��炷
                audioSource.PlayOneShot(sound3);
                if (feedbackText) feedbackText.text = "�~";
                answerInput.text = "";
                answerInput.Select();
                answerInput.ActivateInputField();
            }
        }
        else
        {
            if (feedbackText) feedbackText.text = "��������͂��Ă�������";
        }
    }


    // ���͎��̃T�E���h�Đ�
    private void OnInputChanged(string _)
    {
        if (audioSource != null && sound1 != null)
        {
            audioSource.PlayOneShot(sound1);
        }
    }

    private void OnDestroy()
    {
        {
            if (answerInput != null)
            {
                answerInput.onSubmit.RemoveListener(OnSubmit);
                answerInput.onValueChanged.RemoveListener(OnInputChanged);
            }


            if (difficultyDropdown != null)
                difficultyDropdown.onValueChanged.RemoveListener(OnDifficultyChanged);

        }
    }
}


