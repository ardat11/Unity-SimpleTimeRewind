using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TimeManager : PlayerEventSystem
{   
    private List<IRewindable> rewindables = new List<IRewindable>();
    private List<IRewindable> copyRewindables = new List<IRewindable>();
    private Dictionary<int, List<object>> savedStates = new Dictionary<int, List<object>>();
    private bool rewinding = false;
    [SerializeField] private float rewindTime = 5f; // Total time to rewind in seconds
    [SerializeField] private float rewindInterval = 0.1f; // Time between each rewind tick in seconds
    [Header("MoreEffect Settings")]
    [SerializeField] private bool moreEffects = true; // Enable additional effects during rewind
    [SerializeField] private float timeSlow; // Timescale'in ne kadar surede sifirlanacagi
    [SerializeField] private CanvasGroup RewindEffectaPanel;
    [SerializeField] private Transform ManagedGO;

    [SerializeField] private bool copyMode = true;
    [SerializeField] private int copyModeStateLatency = 100;
    private GameObject copyGO;
    protected override void Awake()
    {   
        base.Awake();
        savedStates = new Dictionary<int, List<object>>();
        rewindables = ManagedGO.GetComponentsInChildren<IRewindable>(true).ToList();
        //print("rewindables.count =" + rewindables.Count);

    }
    private void Start()
    {
        StartCoroutine(StateSaver());
    }
    private void OnEnable()
    {   
        GameEvents.AddTimeManager(this);
        playerEventBase.playerEvents.OnRewindStart += StartRewinding;
        playerEventBase.playerEvents.OnRewindStop += OnStopRewind;
    }
    private void OnDisable()
    {   
        GameEvents.RemoveTimeManager(this);
        playerEventBase.playerEvents.OnRewindStart -= StartRewinding;
        playerEventBase.playerEvents.OnRewindStop -= OnStopRewind;
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.B))
        {
            print(savedStates[rewindables[0].Id].Count);
        }
    }
    #region Saving
    private void SaveRewindTick()
    {
        foreach(IRewindable rewindable in rewindables)
        {
            if (!savedStates.ContainsKey(rewindable.Id))
            {
                savedStates[rewindable.Id] = new List<object>();
            }
            if(savedStates[rewindable.Id].Count > copyModeStateLatency)
            {
                //print("SiLiYOM AL");
                savedStates[rewindable.Id].RemoveAt(0); // Remove the oldest state if we exceed the rewind time
            }
            if (savedStates[rewindable.Id].Count >= copyModeStateLatency && copyMode)
            {
                UpdateCopy(rewindable.Id);
            }
            savedStates[rewindable.Id].Add(rewindable.SaveState());
        }

    }
    private void UpdateCopy(int objId)
    {   
        if (copyGO == null)
        {   
            copyGO = Instantiate(ManagedGO.gameObject);
            copyGO.name = ManagedGO.name + "_Copy";
            //remove all monbehaviours from the copyGO
            MonoBehaviour[] monoBehaviours = copyGO.GetComponentsInChildren<MonoBehaviour>(true);
            foreach (MonoBehaviour monoBehaviour in monoBehaviours)
            {   
                if(monoBehaviour is IRewindable) continue; // Skip rewindable components
                Destroy(monoBehaviour);
            }

            SpriteRenderer[] spriteRenderers = copyGO.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0.5f);
            }
            //make all rigidbody2D in the copy kinematic
            Rigidbody2D[] rigidbodies = copyGO.GetComponentsInChildren<Rigidbody2D>(true);
            foreach (Rigidbody2D rb in rigidbodies)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
            //make all colliders in the copy trigger
            Collider2D[] colliders = copyGO.GetComponentsInChildren<Collider2D>(true);
            foreach (Collider2D col in colliders)
            {
                col.isTrigger = true;
            }
            copyRewindables = copyGO.GetComponentsInChildren<IRewindable>(true).ToList();
            foreach (IRewindable rewindable in copyRewindables)
            {
                foreach(IRewindable rewindable1 in rewindables)
                {
                    if(rewindable1.GetType() == rewindable.GetType())
                    {
                        rewindable.Id = rewindable1.Id; // Set the same ID as the original rewindable
                        break;
                    }
                }
            }
        }
        foreach (IRewindable rewindable in copyRewindables)
        {   
            //print("trying to update copy with id: " + rewindable.Id);
            if (rewindable.Id == objId)
            {
                rewindable.Rewind(savedStates[objId][savedStates[objId].Count - copyModeStateLatency],false);

            }
        }
    }
    private IEnumerator StateSaver()
    {
        while (true)
        {
            if (!rewinding)
            {
                SaveRewindTick();
                //print("Saving");
            }
            yield return new WaitForSeconds(rewindInterval); // Adjust the interval as needed
        }

    }
    #endregion
    #region Rewinding
    private bool RewindTick()
    {
        bool succesful = true;
        foreach (IRewindable rewindable in rewindables)
        {
            if (savedStates.ContainsKey(rewindable.Id) && savedStates[rewindable.Id].Count > 0)
            {
                object state = savedStates[rewindable.Id].Pop();
                rewindable.Rewind(state);
                
            }
            else
            {
                succesful = false; // If any rewindable has no states left, we stop rewinding
            }
        }
        return succesful;
    }
    private void EffectedRewind(float timer = Mathf.Infinity)
    {
        StartCoroutine(SlowMoCoroutine(timer));
    }
    private IEnumerator SlowMoCoroutine(float timer = Mathf.Infinity) //YAP: her oyuncu kendisininkini calistiracagi icin timescale kullanmak yanlis. sadece oyuncuyu etkileyecek sekilde duzenlenmeli
    {
        while(true)
        {
            //time.timescale'i timeslow kadar surede sifirla
            Time.timeScale -= Time.deltaTime / timeSlow;
            RewindEffectaPanel.alpha = Mathf.Lerp(RewindEffectaPanel.alpha, 1f, Time.deltaTime / timeSlow);
            yield return null;
            if (Time.timeScale <= 0.01f)
            {
                Time.timeScale = 1f; // Ensure we reach exactly 0
                Rewind(timer);
                break;
            }
        }
    }
    public void StartRewinding(float timer)
    {
        if(moreEffects) EffectedRewind(timer);
        else Rewind(timer);
    }
    private void StartRewinding()
    {
        if (moreEffects) EffectedRewind();
        else Rewind();
    }
    private void Rewind(float timer = Mathf.Infinity)
    {
        rewinding = true;
        StartCoroutine(Rewinder(timer));
    }
    private void OnStopRewind()
    {   
        Time.timeScale = 1f; // Reset time scale
        RewindEffectaPanel.alpha = 0f; // Reset the rewind effect panel
        StopAllCoroutines();
        ClearRewinders();
        rewinding = false;
        StartCoroutine(StateSaver());
    }
    private IEnumerator Rewinder(float timer)
    {   
        float startTime = Time.time;
        while (Time.time -startTime <timer )
        {
            if(!RewindTick())
            {
                OnStopRewind();
                break;
            }
            //print(Time.time - startTime);
            yield return new WaitForSeconds(rewindInterval); // Adjust the interval as needed
        }
    }
    #endregion
    private void ClearRewinders()
    {
        foreach(List<object> states in savedStates.Values)
        {
            states.Clear();
        }
    }
}
public interface IRewindable
{
    public int Id { get; set; }

    public void Initialize();
    public object SaveState(); //Save
    public void Rewind(object obj,bool isReal = true); //Load
    
    
}
public static class RandomIdGiver
{
    private static readonly List<int> ids = new List<int>();
    public static int GetRandomId()
    {
        int id = Random.Range(0, 1000000);
        while (ids.Contains(id))
        {
            id = Random.Range(0, 1000000);
        }
        ids.Add(id);
        return id;
    }
}
