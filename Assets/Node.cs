using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class Node : MonoBehaviour,
    IPointerClickHandler,
    IDragHandler,
    IEndDragHandler,
    IPointerEnterHandler,
    IPointerExitHandler

    
{
    public Color defaultNoteColorA;
    public Color defaultNoteColorB;
    public Color defaultColor;
    public Color hoveredColor;
    public Color flashColor;
    SpriteRenderer sprite;
    LineRenderer lineRend;
    int nodeId;
    public bool pulsedThisTick = false;
    public GameObject signalPrefab;

    public GameObject board;

    List<Node> children;
    List<GameObject> linksToMe;

    // VST inputs
    public float release = 0;
    public float filter = 0;
    public float voicing = 0;
    public int waveform = 1; // 1 is sine
    public int note = 72; // 72 is c5

    public Toggle waveform_toggle;
    public Toggle note_toggle;

    float noteLength = 0.05f;

    // maps node ids to links for deleting signals mid-travel
    Dictionary<int, GameObject> links;

    public AudioMixerGroup assignedHelm;
    public int assignedHelmIdx;
    AudioSource source;
    public AudioHelm.HelmController helmController;

    float pitch_mod = -3f;

    // Start is called before the first frame update
    void Start()
    {
        transform.position.Set(transform.position.x, transform.position.y, 0);

        children = new List<Node>();
        linksToMe = new List<GameObject>();
        links = new Dictionary<int, GameObject>();

        board = GameObject.FindGameObjectWithTag("HoveredNodeHelper");
        nodeId = board.GetComponent<BoardState>().nodeCount++;
        transform.GetChild(0).GetComponent<TextMeshPro>().SetText(""+nodeId);

        sprite = GetComponent<SpriteRenderer>();
        lineRend = GetComponent<LineRenderer>();
        lineRend.positionCount = 2;
        resetLine();

        StartCoroutine(grow());

        waveform_toggle = board.GetComponent<BoardState>().default_waveform_toggle;
        note_toggle = board.GetComponent<BoardState>().default_note_toggle;

        board.GetComponent<BoardState>().currentNodeCount++;
        board.GetComponent<BoardState>().populateNodeParams(this);
        

        source = GetComponent<AudioSource>();
        helmController = GetComponent<AudioHelm.HelmController>();
        board.GetComponent<BoardState>().assign_helm(this);
        source.outputAudioMixerGroup = assignedHelm;

        select();

        

    }

    IEnumerator grow()
    {
        float end_size = transform.localScale.x;
        float total = 0.04f;
        for (float elapsed = 0f; elapsed <= total; elapsed += Time.deltaTime)
        {
            float scale = Mathf.Lerp(.3f, end_size, elapsed / total);
            transform.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        helmController.SetParameterValue(AudioHelm.Param.kOsc1Transpose, board.GetComponent<BoardState>().tick * pitch_mod + 1f);
        helmController.SetParameterValue(AudioHelm.Param.kOsc2Transpose, board.GetComponent<BoardState>().tick * pitch_mod + 1f);

        if (board.GetComponent<BoardState>().hoveredNode == gameObject)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                print_node_info();
                pulse();
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                update_patch();
            }

            
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            select();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            delete();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 end = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        end.z = 0f;
        lineRend.SetPosition(0, new Vector3(transform.position.x, transform.position.y, 0f));
        lineRend.SetPosition(1, end);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        resetLine();

        if(board.GetComponent<BoardState>().hoveredNode)
        {
           GameObject newChild = board.GetComponent<BoardState>().hoveredNode;
           if (newChild.GetComponent<Node>().nodeId == nodeId)
            {
                print("error, tried to link a node to itself");
                return;
            }

            // logically link child node to this node
            children.Add(newChild.GetComponent<Node>());

            // create permanent line between nodes
            var empty = new GameObject();
            empty.transform.SetParent(transform);
            empty.name = "Link";
            LineRenderer newLine = empty.AddComponent<LineRenderer>();
            newLine.positionCount = 2;
            newLine.SetPosition(0, new Vector3(transform.position.x, transform.position.y, 0f));
            newLine.SetPosition(1, new Vector3(newChild.transform.position.x, newChild.transform.position.y, 0f));
            newLine.startWidth = lineRend.startWidth;
            newLine.endWidth = lineRend.endWidth;
            newLine.material = lineRend.material;
            newLine.startColor = lineRend.startColor;
            newLine.endColor = lineRend.endColor;
            newLine.sortingLayerName = lineRend.sortingLayerName;

            newChild.GetComponent<Node>().linksToMe.Add(empty);
            links.Add(newChild.GetComponent<Node>().nodeId, empty);
        }
    }

    void resetLine()
    {
        lineRend.SetPosition(0, new Vector3(transform.position.x, transform.position.y, 0f));
        lineRend.SetPosition(1, new Vector3(transform.position.x, transform.position.y, 0f));
    }
    

    public void OnPointerEnter(PointerEventData eventData)
    {
        board.GetComponent<BoardState>().hoveredNode = this.gameObject;
        StartCoroutine(highlightNode());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        board.GetComponent<BoardState>().hoveredNode = null;
        StartCoroutine(dehighlightNode());
    }

    IEnumerator highlightNode()
    {
        if (board.GetComponent<BoardState>().selectedNode == this)
            yield break;

        float total = 0.04f;
        for (float elapsed = 0f; elapsed <= total; elapsed += Time.deltaTime)
        {
            sprite.color = Color.Lerp(defaultColor, hoveredColor, elapsed / total);
            yield return null;
        }
    }

    IEnumerator dehighlightNode()
    {
        if (board.GetComponent<BoardState>().selectedNode == this)
        {
            yield break;
        }

        float total = 0.12f;
        for (float elapsed = 0f; elapsed <= total; elapsed += Time.deltaTime)
        {
            sprite.color = Color.Lerp(hoveredColor, defaultColor, elapsed / total);
            yield return null;
        }
    }

    void pulse()
    {

        

        StartCoroutine(visualPulse());
        StartCoroutine(passPulse());

        update_patch();


        StartCoroutine(play_note());


    }

    IEnumerator play_note()
    {
        float total = Random.Range(0f, 0.075f);

        for(float elapsed = 0; elapsed < total; elapsed += Time.deltaTime)
        {
            yield return null;
        }

        helmController.NoteOn(note, 1.0f, noteLength);
    }

    IEnumerator visualPulse()
    {
        Color returnColor = defaultColor;
        Color returnNoteColorA = defaultNoteColorA;
        Color returnNoteColorB = defaultNoteColorB;

        Image background = note_toggle.gameObject.transform.Find("Background").Find("Checkmark").GetComponent<Image>();

        if (board.GetComponent<BoardState>().selectedNode == this)
        {
            returnColor = hoveredColor;
        }

        float total = board.GetComponent<BoardState>().tick * 0.25f;
        for (float elapsed = 0f; elapsed <= total; elapsed += Time.deltaTime)
        {
            background.color = Color.Lerp(returnNoteColorA, flashColor, elapsed / total);

            ColorBlock colors = note_toggle.colors;
            colors.normalColor = Color.Lerp(returnNoteColorB, flashColor, elapsed / total);
            note_toggle.colors = colors;

            sprite.color = Color.Lerp(returnColor, flashColor, elapsed / total);
            yield return null;
        }
        for (float elapsed = 0f; elapsed <= total; elapsed += Time.deltaTime)
        {
            background.color = Color.Lerp(flashColor, returnNoteColorA, elapsed / total);

            ColorBlock colors = note_toggle.colors;
            colors.normalColor = Color.Lerp(flashColor, returnNoteColorB, elapsed / total) ;
            note_toggle.colors = colors;

            sprite.color = Color.Lerp(flashColor, returnColor, elapsed / total);
            yield return null;
        }

        


        
    }

    IEnumerator passPulse()
    {
        pulsedThisTick = true;
        transform.GetChild(0).GetComponent<TextMeshPro>().SetText("" + pulsedThisTick);

        for (int i = 0; i < children.Count; i++)
        {
                GameObject new_signal = Instantiate(signalPrefab, transform.position, Quaternion.identity);
                new_signal.GetComponent<PulseSignal>().start = transform.position;
                new_signal.GetComponent<PulseSignal>().dest = children[i].gameObject.transform.position;
                new_signal.transform.SetParent(links[children[i].GetComponent<Node>().nodeId].transform);
        }

        float tick_granularity = 0.1f;

        for (float elapsed = 0; elapsed <= board.GetComponent<BoardState>().tick * tick_granularity; elapsed += Time.deltaTime)
        {
            yield return null;
        }
        pulsedThisTick = false;
        transform.GetChild(0).GetComponent<TextMeshPro>().SetText("" + pulsedThisTick);
        for (float elapsed = 0; elapsed <= board.GetComponent<BoardState>().tick * (1f - tick_granularity); elapsed += Time.deltaTime)
        {
            yield return null;
        }


        for (int i = 0; i < children.Count; i++)
        {
            if (!children[i].pulsedThisTick)
                children[i].pulse();
        }
        
        
    }

    void select()
    {
        
        var old = board.GetComponent<BoardState>().selectedNode;

        board.GetComponent<BoardState>().selectedNode = this;
        if (old != null)
        {
            if (old != board.GetComponent<BoardState>().selectedNode)
            {
                StartCoroutine(old.dehighlightNode());
            }
        }

        board.GetComponent<BoardState>().toggle_ui(true);
        board.GetComponent<BoardState>().loadUI();


    }
     void delete()
    {

        // remove links from objects that i connect to
        for (int i = 0; i < transform.childCount; i++)
        {
            for (int j = 0; j < children.Count; j++)
            {
                children[j].linksToMe.Remove(transform.GetChild(i).gameObject);
            }
        }


        // remove links of nodes that connect to me
        for (int i = 0; i < linksToMe.Count; i++)
        {
            var node_to_update = linksToMe[i].transform.parent.gameObject.GetComponent<Node>();
            node_to_update.children.Remove(this);
            Destroy(linksToMe[i]);
        }

        if (board.GetComponent<BoardState>().selectedNode == this)
        {
            board.GetComponent<BoardState>().toggle_ui(false);
        }
        board.GetComponent<BoardState>().currentNodeCount--;
        board.GetComponent<BoardState>().helms_free[assignedHelmIdx] = true;
       Destroy(gameObject);
    }

    void print_node_info()
    {
        print("printing info about node " + nodeId);
        print("release: " + release);
        print("filter: " + filter);
        print("voicing: " + voicing);
        print("waveform: " + waveform);
        print("note: " + note);
    }

    public void update_patch()
    {
        assignedHelm.audioMixer.SetFloat("amprelease" + assignedHelmIdx, release);
        helmController.SetParameterPercent(AudioHelm.Param.kOsc1UnisonVoices, voicing);
        helmController.SetParameterPercent(AudioHelm.Param.kOsc2UnisonVoices, voicing);
        helmController.SetParameterPercent(AudioHelm.Param.kReverbDryWet, filter);

        helmController.SetParameterValue(AudioHelm.Param.kOsc1Waveform, waveform);
        helmController.SetParameterValue(AudioHelm.Param.kOsc2Waveform, waveform);

        
    }

}
