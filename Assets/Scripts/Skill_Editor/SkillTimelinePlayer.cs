using System.Collections.Generic;
using UnityEngine;

public class SkillTimelinePlayer
{
    private SkillConfig _config;
    private GameObject _caster;
    private float _curTime;
    private bool _isPlaying;

    private HashSet<TimelineTrackEvent> _fired = new HashSet<TimelineTrackEvent>();
    private Animator _anim;
    private AudioSource _audio;

    public System.Action OnSkillEnd;

    public void Init(GameObject caster, SkillConfig config)
    {
        _caster = caster;
        _config = config;
        _anim = caster.GetComponentInChildren<Animator>();
        _audio = caster.GetComponentInChildren<AudioSource>();
        _isPlaying = true;
        _curTime = 0;
        _fired.Clear();
    }

    public void Update(float dt)
    {
        if (!_isPlaying || !_config) return;
        _curTime += dt;

        foreach (var e in _config.allEvents)
        {
            if (_fired.Contains(e)) continue;
            if (_curTime >= e.triggerTime)
            {
                FireEvent(e);
                _fired.Add(e);
            }
        }

        if (_curTime >= _config.skillTotalTime) Stop();
    }

    private void FireEvent(TimelineTrackEvent e)
    {
        switch (e.trackType)
        {
            case SkillTrackType.Animation:
                _anim.CrossFade(e.animClip.name, e.fadeIn);
                _anim.speed = e.animSpeed;
                break;

            case SkillTrackType.Audio:
                _audio.PlayOneShot(e.audioClip, e.audioVolume);
                break;

            case SkillTrackType.Effect:
                SpawnEffect(e);
                break;

            case SkillTrackType.HitBox:
                SetCollider(e, true);
                break;

            case SkillTrackType.AttackEvent:
                e.attackEvent?.Invoke();
                break;
        }
    }

    private void SpawnEffect(TimelineTrackEvent e)
    {
        if (!e.effectPrefab) return;
        var follow = string.IsNullOrEmpty(e.followPath)
            ? _caster.transform
            : _caster.transform.Find(e.followPath) ?? _caster.transform;

        var ins = Object.Instantiate(e.effectPrefab,
            follow.TransformPoint(e.effectOffset),
            follow.rotation, follow);
    }

    private void SetCollider(TimelineTrackEvent e, bool enable)
    {
        if (!e.hitBoxOwner) return;
        var cols = e.hitBoxOwner.GetComponentsInChildren<Collider>();
        if (e.colliderIndex >= 0 && e.colliderIndex < cols.Length)
            cols[e.colliderIndex].enabled = enable;
    }

    public void Stop()
    {
        _isPlaying = false;
        _curTime = 0;

        // 自动淡入回 Idle
        if (_anim)
        {
            foreach (var e in _config.allEvents)
            {
                if (e.trackType == SkillTrackType.Animation)
                {
                    _anim.CrossFade("Idle", e.fadeOut);
                    break;
                }
            }
        }

        OnSkillEnd?.Invoke();
    }

    public bool CanPlay => !_isPlaying;
}