using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class BoardState : MonoBehaviour
{
    public GameObject hoveredNode;
    public int nodeCount = 0;
    public float tick = 2f;
    public Node selectedNode;

    public int currentNodeCount = 0;

    public Slider slider_R; // release
    public Slider slider_Y; // filter
    public Slider slider_P; // voicing

    public ToggleGroup tg_waveform;
    public ToggleGroup tg_note;

    public Toggle default_note_toggle;
    public Toggle default_waveform_toggle;

    public Transform waveform_holder;
    public Transform slider_holder;
    public Transform note_holder;

    public Slider tempo_slider;

    public AudioMixerGroup h1;
    public AudioMixerGroup h2;
    public AudioMixerGroup h3;
    public AudioMixerGroup h4;
    public AudioMixerGroup h5;
    public AudioMixerGroup h6;
    public AudioMixerGroup h7;
    public AudioMixerGroup h8;
    public AudioMixerGroup h9;
    public AudioMixerGroup h10;
    public AudioMixerGroup h11;
    public AudioMixerGroup h12;
    public AudioMixerGroup h13;
    public AudioMixerGroup h14;
    public AudioMixerGroup h15;

    List<AudioMixerGroup> helms;
    public List<bool> helms_free;

    public void loadUI()
    {
        slider_R.value = selectedNode.release;
        slider_Y.value = selectedNode.filter;
        slider_P.value = selectedNode.voicing;
        selectedNode.waveform_toggle.isOn = true;
        selectedNode.note_toggle.isOn = true;
    }

    public void storeUI()
    {
        if (selectedNode != null)
        {
            selectedNode.release = slider_R.value;
            selectedNode.filter = slider_Y.value;
            selectedNode.voicing = slider_P.value;

            foreach (Toggle toggle in tg_note.ActiveToggles())
            {
                selectedNode.note = int.Parse(toggle.gameObject.name);
                selectedNode.note_toggle = toggle;
            }

            foreach (Toggle toggle in tg_waveform.ActiveToggles())
            {
                selectedNode.waveform = int.Parse(toggle.gameObject.name);
                selectedNode.waveform_toggle = toggle;
            }
        }
    }

    public void populateNodeParams(Node new_node)
    {
        if (selectedNode == null) return;
        new_node.release = selectedNode.release;
        new_node.filter = selectedNode.filter;
        new_node.voicing = selectedNode.voicing;
        new_node.note = selectedNode.note;
        new_node.waveform = selectedNode.waveform;
        new_node.waveform_toggle = selectedNode.waveform_toggle;
        new_node.note_toggle = selectedNode.note_toggle;
    }

    private void Start()
    {
        Screen.SetResolution(1350, 750, false);
        StartCoroutine(start_disable());

        helms = new List<AudioMixerGroup>();

        helms.Add(h1);
        helms.Add(h2);
        helms.Add(h3);
        helms.Add(h4);
        helms.Add(h5);
        helms.Add(h6);
        helms.Add(h7);
        helms.Add(h8);
        helms.Add(h9);
        helms.Add(h10);
        helms.Add(h11);
        helms.Add(h12);
        helms.Add(h13);
        helms.Add(h14);
        helms.Add(h15);

        helms_free = new List<bool>();
        for (int i = 0; i < 20; i++)
        {
            helms_free.Add(true);
        }
    }

    public void assign_helm(Node node)
    {
        for (int i = 0; i < 20; i++)
        {
            if (helms_free[i])
            {
                node.assignedHelm = helms[i];
                node.assignedHelmIdx = i;
                node.helmController.channel = i+1;
                helms_free[i] = false;
                print("assigned node helm #" + i);
                return;
            }
        }
    }

    private void Update()
    {
        tick = tempo_slider.value;
        storeUI();
    }

    public void toggle_ui(bool b)
    {
        print(b);

        if (b == false)
        {
            tg_waveform.SetAllTogglesOff();
            tg_note.SetAllTogglesOff();
            slider_R.value = 0;
            slider_Y.value = 0;
            slider_P.value = 0;
        }

        print("Disabling!!!");

        foreach (Toggle toggle in waveform_holder.GetComponentsInChildren<Toggle>() )
        {
            toggle.interactable = b;
        }
        foreach (Toggle toggle in note_holder.GetComponentsInChildren<Toggle>())
        {
            toggle.interactable = b;
        }
        foreach (Slider slider in slider_holder.GetComponentsInChildren<Slider>())
        {
            slider.interactable = b;
        }

        print("Done disabling!!!");

    }

    IEnumerator start_disable()
    {
        for (float elapsed = 0f; elapsed < 0.01f; elapsed+=Time.deltaTime)
        {
            yield return null;
        }

        toggle_ui(false);
    }

}
