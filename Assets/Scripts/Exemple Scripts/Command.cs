using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICommand
{
    public void Execute(params CommandArguments[] args)
    {
        
    }
}

[Serializable]
public class CommandArguments
{
    public string ID;
    public object Value;
}
