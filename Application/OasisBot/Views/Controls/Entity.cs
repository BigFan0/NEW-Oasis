using System;
using RSBot.Core;
using RSBot.Core.Components;
using RSBot.Core.Event;
using RSBot.Core.Extensions;
using RSBot.Core.Objects.Spawn;
using SDUI.Controls;

namespace RSBot.Views.Controls;

public partial class Entity : DoubleBufferedControl
{
    public Entity()
    {
        global::RSBot.Core.UiThreadGuard.Apply();
        InitializeComponent();
        SubscribeEvents();
    }

    /// <summary>
    ///     Subscribes the events.
    /// </summary>
    private void SubscribeEvents()
    {
        EventManager.SubscribeEvent("OnSelectEntity", new Action<SpawnedBionic>(OnSelectEntity));
        EventManager.SubscribeEvent("OnDeselectEntity", OnDeselectEntity);
        EventManager.SubscribeEvent("OnUpdateEntityHp", new Action<SpawnedBionic>(OnUpdateEntityHp));
        EventManager.SubscribeEvent("OnKillSelectedEnemy", OnKillSelectedEnemy);
        EventManager.SubscribeEvent("OnAgentServerDisconnected", OnAgentServerDisconnected);
        EventManager.SubscribeEvent("OnInitialized", OnInitialized);
    }

    private void OnInitialized()
    {
        this.SafeInvoke(() =>
        {
            lblEntityName.Text = LanguageManager.GetLang("LabelEntityName");
        });
    }

    /// <summary>
    ///     Fired when an entity was selected
    /// </summary>
    private void OnSelectEntity(SpawnedBionic entity)
    {
        this.SafeInvoke(() =>
        {
            lblType.Text = string.Empty;
            if (entity is SpawnedPlayer player)
                lblEntityName.Text = player.Name;
            else
                lblEntityName.Text = entity.Record.GetRealName();

            if (entity is SpawnedMonster monster)
            {
                progressHP.Value = monster.Health;
                progressHP.Maximum = monster.MaxHealth;

                lblType.Text = monster.Rarity.GetName();
            }
            else
            {
                progressHP.Value = 100;
                progressHP.Maximum = 100;

                if (Game.Player.State.DialogState is { IsInDialog: true })
                    lblType.Text = "<in conversation>";
            }
        });
    }

    /// <summary>
    ///     Core_s the on update selected entity hp.
    /// </summary>
    private void OnUpdateEntityHp(SpawnedBionic entity)
    {
        this.SafeInvoke(() =>
        {
            if (Game.SelectedEntity?.UniqueId != entity.UniqueId)
                return;

            if (!entity.HasHealth)
            {
                progressHP.Value = 100;
                progressHP.Maximum = 100;
                return;
            }

            if (entity is SpawnedMonster monster)
            {
                progressHP.Value = monster.Health;
                progressHP.Maximum = monster.MaxHealth;
            }
        });
    }

    /// <summary>
    ///     Fired when an entity was deselected
    /// </summary>
    private void OnDeselectEntity()
    {
        this.SafeInvoke(() =>
        {
            Clear();
        });
    }

    /// <summary>
    ///     Fired when the selected entity was killed
    /// </summary>
    private void OnKillSelectedEnemy()
    {
        this.SafeInvoke(() =>
        {
            Clear();
        });
    }

    /// <summary>
    ///     Reset UI after character disconnect
    /// </summary>
    private void OnAgentServerDisconnected()
    {
        this.SafeInvoke(Clear);
    }

    /// <summary>
    ///     Clear the control
    /// </summary>
    private void Clear()
    {
        lblEntityName.Text = LanguageManager.GetLang("LabelEntityName");
        progressHP.Value = 0;
        progressHP.Maximum = 100;
        lblType.Text = "";
    }
}
