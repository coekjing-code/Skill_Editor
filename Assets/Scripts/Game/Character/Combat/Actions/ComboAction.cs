using UnityEngine;

public class ComboAction : CombatAction
{
    private ComboData comboData;
    private int currentStep = 0;
    private float timer = 0f;
    private bool waitingForInput = false;

    public ComboAction(CharacterBrain brain, ComboData data) : base(brain)
    {
        comboData = data;
    }

    public override bool CanStart()
    {
        var tagController = brain.GetComponent<CharacterAnimationTagController>();
        return !tagController.HasTag(AnimationTag.Attack);
    }

    public override void Start()
    {
        currentStep = 0;
        PlayStep(currentStep);
    }

    private void PlayStep(int stepIndex)
    {
        if (stepIndex >= comboData.steps.Length) return;

        var step = comboData.steps[stepIndex];
        brain.Animator.PlayAction(step.animationName);
        timer = 0f;
        waitingForInput = false;
    }

    public override void Tick()
    {
        if (currentStep >= comboData.steps.Length) return;

        var step = comboData.steps[currentStep];
        timer += Time.deltaTime;

        AnimatorStateInfo state = brain.Animator.animator.GetCurrentAnimatorStateInfo(0);

        // 检测 Cancel Window
        if (!waitingForInput && state.normalizedTime >= step.cancelWindowStart && state.normalizedTime <= step.cancelWindowEnd)
        {
            waitingForInput = true;
        }

        // 检测输入
        if (waitingForInput && brain.Input.InputBuffer.ConsumeInput(BufferedInputType.Attack))
        {
            currentStep++;
            if (currentStep < comboData.steps.Length)
            {
                PlayStep(currentStep);
            }
            else
            {
                Stop();
            }
        }

        // 动画结束自动退出
        if (state.normalizedTime >= 0.95f)
        {
            if (currentStep >= comboData.steps.Length)
                Stop();
        }
    }

    public override void Stop()
    {
        brain.Combat.StopCurrentAction();
    }
}