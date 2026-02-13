using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using Unity.VisualScripting;
using System.Diagnostics;

[RequireComponent(typeof(BoxCollider))]
public class AnimationTrigger : MonoBehaviour
{
    #region Reference
    public Animator an;
    BoxCollider col;
    [SerializeField]
    AnimationClip animationToPlay;

    private void Start()
    {
        if (an == null && transform.childCount > 1)
        {
            an = transform.GetChild(0).GetComponent<Animator>();
            if (an == null)
            {
                an = transform.GetChild(0).AddComponent<Animator>();
            }
            col = GetComponent<BoxCollider>();
        }
        if ( col != null)
        {
            col.isTrigger = true;
        }

    }

    #endregion

    #region Playables Param

    PlayableGraph graph;
    AnimationPlayableOutput output;
    AnimationLayerMixerPlayable mainLayer;
    AnimationClipPlayable clip; 
    #endregion


    private void OnEnable()
    {
        graph = PlayableGraph.Create("trigger Graphe");
        output = AnimationPlayableOutput.Create(graph, "output", an);


        mainLayer = AnimationLayerMixerPlayable.Create(graph, 1);
        output.SetSourcePlayable(mainLayer, 0);
        clip = AnimationClipPlayable.Create(graph, animationToPlay);
        clip = AnimationClipPlayable.Create(graph, animationToPlay);
        graph.Connect(clip, 0, mainLayer, 0);

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
             graph.Play();
        }
        var stopWatch = new Stopwatch();
    }
    private void OnDisable()
    {
        if (graph.IsValid())
        {
            graph.Destroy();
        }
    }
}

