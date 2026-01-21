using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using TypeReferences;

public class StateMachine : MonoBehaviour
{
    [SerializeField, Inherits(typeof(State))] private TypeReference defaultState;
    [SerializeReference, SubclassSelector] private List<State> states = new List<State>();
    private State currentState;
    private bool isInitialized;
    public State CurrentState => currentState;
    private void Start()
    {
        foreach (State state in states)
        {
            state.SetOwner(this);
            state.Awake();
        }
        isInitialized = true;
        Reset();
    }

    private void Reset()
    {
        State state = GetState(defaultState.Type);
        if (state != null)
        {
            ChangeState(state);
        }
    }
     public State GetState(Type type)
    {
        foreach (State state in states)
        {
            if (state.GetType() == type)
            {
                return state;
            }
        }
        return null;
    }
    public State GetState<T>() where T : State
    {
        foreach (State state in states)
        {
            if (state is T)
            {
                return state;
            }
        }
        return null;
    }

    private void Update()
    {
        currentState?.Update();
    }

    private void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    public bool ChangeState<T>() where T : State
    {
        if(isInitialized == false)
        {
            return false;
        }

        State newState = GetState<T>();
        if(newState != null)
        {
            return ChangeState(newState);
        }

        return false;
    }

    public bool ChangeState(State newState)
    {
        if (isInitialized == false)
        {
            return false;
        }
        if (currentState != null)
        {
            currentState.OnExit();
            currentState = null;
        }

        if (newState != null)
        {
            currentState = newState;
            currentState.OnEnter();

            return true;
        }
        return false;
    }

    private void OnDestroy()
    {
        foreach (State state in states)
        {
            state.OnDestroy();
        }
    }
}

[Serializable]
public abstract class State
{
    protected StateMachine owner;
    [SerializeField] protected string id;

    public StateMachine Owner => owner;
    public string Id => id;

    public void SetOwner(StateMachine stateOwner)
    {
        if (owner == null)
        {
            owner = stateOwner;
        }
    }
    public virtual void Awake() { }
    public virtual void OnEnter() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void OnExit() { }
    public virtual void OnDestroy() { }
    public virtual void OnCollisionEnter2D(Collision2D collision) { }
    public virtual void OnTriggerEnter2D(Collider2D collision) { }
    public virtual void OnTriggerExit2D(Collider2D collision) { }
}
