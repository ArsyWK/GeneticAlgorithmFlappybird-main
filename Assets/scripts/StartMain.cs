using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class StartMain : MonoBehaviour
{
    public GameObject bird;
    public GameObject land;
    public GameObject back_ground;
    public Sprite[] back_list;
    public GameObject settingPanel;
    public GameObject arrow;
    public Vector3 xArrow;

    private GameObject nowPressBtn = null;
    public static StartMain instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Don't destroy this object
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        int index = Random.Range(0, back_list.Length);
        back_ground.GetComponent<SpriteRenderer>().sprite = back_list[index];
        settingPanel.SetActive(false);
    }

    void Update()
    {
        arrow.SetActive(settingPanel.activeSelf);

        foreach (Touch touch in Input.touches)
        {
            HandleTouch(touch.fingerId, touch.position, touch.phase);
        }

        if (Input.touchCount == 0)
        {
            if (Input.GetMouseButtonDown(0))
                HandleTouch(10, Input.mousePosition, TouchPhase.Began);
            if (Input.GetMouseButton(0))
                HandleTouch(10, Input.mousePosition, TouchPhase.Moved);
            if (Input.GetMouseButtonUp(0))
                HandleTouch(10, Input.mousePosition, TouchPhase.Ended);
        }
    }

    private void HandleTouch(int fingerId, Vector2 touchPos, TouchPhase phase)
    {
        Vector3 wp = Camera.main.ScreenToWorldPoint(touchPos);
        Vector2 worldPos = new Vector2(wp.x, wp.y);

        switch (phase)
        {
            case TouchPhase.Began:
                foreach (Collider2D c in Physics2D.OverlapPointAll(worldPos))
                {
                    string name = c.gameObject.name;
                    nowPressBtn = c.gameObject;
                    nowPressBtn.transform.DOMoveY(c.transform.position.y - 0.03f, 0f);
                    MoveArrowTo(c);

                    switch (name)
                    {
                        case "Elite":
                            DataHolder.instance.selectionType = DataHolder.SelectionType.Elite;
                            break;
                        case "Roullete":
                            DataHolder.instance.selectionType = DataHolder.SelectionType.Roulette;
                            break;
                        case "Tournament":
                            DataHolder.instance.selectionType = DataHolder.SelectionType.Tournament;
                            break;
                        case "UniformCross":
                            DataHolder.instance.crossoverType = DataHolder.CrossoverType.Uniform;
                            break;
                        case "Onepoint":
                            DataHolder.instance.crossoverType = DataHolder.CrossoverType.OnePoint;
                            break;
                        case "Twopoint":
                            DataHolder.instance.crossoverType = DataHolder.CrossoverType.TwoPoint;
                            break;
                        case "Twors":
                            DataHolder.instance.mutationType = DataHolder.MutationType.Twors;
                            break;
                        case "Flipbit":
                            DataHolder.instance.mutationType = DataHolder.MutationType.FlipBit;
                            break;
                        case "Uniform":
                            DataHolder.instance.mutationType = DataHolder.MutationType.Uniform;
                            break;
                        case "SettingGear":
                            settingPanel.SetActive(true);
                            break;
                        case "Exit":
                            settingPanel.SetActive(false);
                            break;
                        case "start_btn":
                            break; // handled on Ended phase
                        default:
                            nowPressBtn = null;
                            break;
                    }
                }
                break;

            case TouchPhase.Ended:
                if (nowPressBtn != null)
                {
                    nowPressBtn.transform.DOMoveY(nowPressBtn.transform.position.y + 0.03f, 0f);

                    foreach (Collider2D c in Physics2D.OverlapPointAll(worldPos))
                    {
                        if (c.gameObject.name == nowPressBtn.name && c.gameObject.name == "start_btn")
                        {
                            OnPressStart();
                        }
                    }

                    nowPressBtn = null;
                }
                break;
        }
    }

    private void MoveArrowTo(Collider2D c)
    {
        if (arrow == null || c == null) return;

        Vector3 worldOffset = c.transform.TransformDirection(new Vector3(xArrow.x, 0, 0));
        arrow.transform.position = new Vector3(
            c.transform.position.x + worldOffset.x,
            c.transform.position.y,
            c.transform.position.z + worldOffset.z
        );
    }

    private void OnPressStart()
    {
        SceneManager.LoadScene(1); // or use scene name: SceneManager.LoadScene("GameScene");
    }
}
