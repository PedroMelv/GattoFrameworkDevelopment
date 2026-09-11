using UnityEngine;

public class FarmTile : Interactable
{
    public enum FarmTileState
    {
        NONE,
        TILLED,
        WATERED
    }

    public Vector2Int GridPosition { get; set; }

    public TileType tileType;

    public FarmTileState farmTileState;


    private StateMachine<FarmTileBaseState> stateMachine;

    private DefaultFarmTileState DEFAULT_STATE;
    private TilledFarmTileState TILLED_STATE;
    private WateredFarmTileState WATERED_STATE;

    private void Start()
    {
        DEFAULT_STATE = new DefaultFarmTileState(this);
        TILLED_STATE = new TilledFarmTileState(this);
        WATERED_STATE = new WateredFarmTileState(this);

        stateMachine = new StateMachine<FarmTileBaseState>(DEFAULT_STATE);

        stateMachine.AddAnyTransition(DEFAULT_STATE, () => farmTileState == FarmTileState.NONE);
        stateMachine.AddAnyTransition(TILLED_STATE, () => farmTileState == FarmTileState.TILLED);
        stateMachine.AddAnyTransition(WATERED_STATE, () => farmTileState == FarmTileState.WATERED);
    }

    private void Update()
    {
        stateMachine.Update(Time.deltaTime);
    }


    public override bool CanInteract(InteractionContext ctx)
    {
        if (ctx.InteractorInventory == null)
        {
            return false;
        }

        return stateMachine.CurrentState.CanInteract(ctx);
    }

    public override void OnInteract(InteractionContext ctx)
    {
        stateMachine.CurrentState.Interact(ctx);
    }


    private abstract class FarmTileBaseState : BaseState
    {
        protected FarmTile tile;

        public FarmTileBaseState(FarmTile tile)
        {
            this.tile = tile;
        }

        public override void Enter() { }

        public override void Exit() { }

        public override void Update(float deltaTime) { }

        public abstract bool CanInteract(InteractionContext ctx);
        public abstract void Interact(InteractionContext ctx);
    }

    private class DefaultFarmTileState : FarmTileBaseState
    {
        public DefaultFarmTileState(FarmTile tile) : base(tile) { }

        public override bool CanInteract(InteractionContext ctx)
        {
            if (ctx.InteractorInventory == null) return false;

            ItemInstance heldItem = ctx.InteractorInventory.GetSelectedItem();

            if (heldItem == null || heldItem.itemDefinition == null) return false;

            if(heldItem.itemDefinition.HasCapability(ItemCapability.TILL))
            {
                return true;
            }

            return false;
        }
        public override void Interact(InteractionContext ctx)
        {
            tile.farmTileState = FarmTileState.TILLED;
            Debug.Log("Farm tile tilled. ", tile.gameObject);
        }
    }

    private class TilledFarmTileState : FarmTileBaseState
    {
        public TilledFarmTileState(FarmTile tile) : base(tile) { }

        public override bool CanInteract(InteractionContext ctx)
        {
            if (ctx.InteractorInventory == null) return false;

            ItemInstance heldItem = ctx.InteractorInventory.GetSelectedItem();

            if (heldItem == null) return false;

            if (heldItem.itemDefinition.HasCapability(ItemCapability.WATER))
            {
                return true;
            }

            return false;
        }
        public override void Interact(InteractionContext ctx)
        {
            tile.farmTileState = FarmTileState.WATERED;
            Debug.Log("Farm tile watered. ", tile.gameObject);
        }
    }

    private class WateredFarmTileState : FarmTileBaseState
    {
        public WateredFarmTileState(FarmTile tile) : base(tile) { }

        public override bool CanInteract(InteractionContext ctx)
        {
            return false;
        }
        public override void Interact(InteractionContext ctx)
        {
        }
    }
}