using UnityEngine;

public class SkillPlayerTest : MonoBehaviour
{
    public SkillConfig skill;
    public string idleAnim = "Idle";

    private SkillTimelinePlayer _player;

    void Awake()
    {
        _player = new SkillTimelinePlayer();
        _player.OnSkillEnd += OnEnd;
    }

    void Update()
    {
        _player?.Update(Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.A) && _player.CanPlay)
            _player.Init(gameObject, skill);
    }

    void OnEnd()
    {
        var anim = GetComponentInChildren<Animator>();
        if (anim) anim.Play(idleAnim);
    }
}