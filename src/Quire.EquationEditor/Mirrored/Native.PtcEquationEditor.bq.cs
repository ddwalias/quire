#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bq
{
    [MirrorName("a")]
    private List<NavigatorState> a_;

    [MirrorName("b")]
    private NavigatorState b_;

    [SkipLocalsInit]
    public bq(NavigatorState state)
    {
        if (state.Current.Fixity == Fixity.Outfix && state.NodeSide == Direction.Indeterminate && state.CaretSide == Direction.Indeterminate && state.Current.DescriptorName != "ScriptableControl")
        {
            throw new ArgumentException("Outfix nodes require a either a node side or caret side", "state");
        }

        a_ = a(state.Current.EquationRootNode);
        if (a(state) == -1)
        {
            state = new NavigatorState(state.Current);
            if (!a_.Contains(state) && state.Current.DescriptorName != "ScriptableControl")
            {
                throw new ArgumentException("unknown navigation state");
            }
        }

        b_ = state;
    }

    public bq(MathNode node, Direction direction)
        : this(new NavigatorState(node, direction))
    {
    }

    public bq(MathNode node, Direction nodeSide, Direction caretSide)
        : this(new NavigatorState(node, nodeSide, caretSide))
    {
    }

    public static bq d(NavigatorState state)
    {
        try
        {
            return new bq(state);
        }
        catch
        {
        }

        return null;
    }

    public MathNode e() => b_.Current;

    public Direction d() => b_.CaretSide;

    public Direction c() => b_.NodeSide;

    public int? b() => b_.OperatorPartIndex;

    public Direction a() => b_.EnterSide;

    public static bq d(Direction direction, MathNode node)
    {
        if (direction == Direction.Indeterminate)
        {
            return new bq(node);
        }

        if (node.DescriptorName == "APPLY")
        {
            return c(direction, node);
        }

        bq result = c(direction, node);
        while (result.e() != null && result.e() != node)
        {
            result.a(DirectionOps.Opposite(direction));
        }

        return result;
    }

    public static bq c(Direction direction, MathNode node)
    {
        return new bq(b(direction, node));
    }

    public bool d(Direction direction)
    {
        return c(direction, b_).Current != null;
    }

    [SkipLocalsInit]
    public NavigatorState b(Direction direction)
    {
        if (e() == null)
        {
            throw new InvalidOperationException("Cannot navigate if current node is null");
        }

        if (direction == Direction.Indeterminate && e().DescriptorName != "ScriptableControl")
        {
            throw new ArgumentException("Cannot navigate in an indeterminate direction", "navigationDirection");
        }

        if (direction != Direction.Left && direction != Direction.Right && e().DescriptorName != "ScriptableControl")
        {
            throw new ArgumentException("Only linear navigation, either left or right, is supported", "navigationDirection");
        }

        if (e().DescriptorName == "APPLY" && d() != Direction.Right)
        {
            throw new InvalidOperationException("Cannot navigate from a function apply from left side.  Navigate from its children instead");
        }

        b_ = c(direction, b_);
        return b_;
    }

    public bool a(MathNode node, Direction direction)
    {
        int index = a(new NavigatorState(node, Direction.Indeterminate, direction));
        int currentIndex = a(f());
        if (index != -1)
        {
            return index < currentIndex;
        }

        return false;
    }

    private NavigatorState c(Direction direction, NavigatorState state)
    {
        if (state.Equals(NavigatorState.Empty))
        {
            return state;
        }

        NavigatorState next = NavigatorState.Empty;
        int index = a(state);
        if (direction == Direction.Left && index > 0)
        {
            next = a_[index - 1];
        }

        if (direction == Direction.Right && index < a_.Count - 1)
        {
            next = a_[index + 1];
        }

        if (next.Equals(NavigatorState.Empty))
        {
            return NavigatorState.Empty;
        }

        next = next.ChangeEnterSide(DirectionOps.Opposite(direction));
        return b(next.EnterSide, next);
    }

    protected static NavigatorState b(Direction direction, MathNode node)
    {
        if (direction == Direction.Indeterminate)
        {
            throw new ArgumentException("Cannot navigate in an indeterminate direction", "direction");
        }

        if (node == null)
        {
            throw new ArgumentNullException("node");
        }

        List<NavigatorState> states = null;
        while (node != null)
        {
            states = a(node);
            if (states.Count > 0)
            {
                break;
            }

            node = node.Parent;
        }

        int index;
        if (direction == Direction.Left)
        {
            index = 0;
        }
        else
        {
            index = states.Count - 1;
        }
        NavigatorState state = states[index].ChangeEnterSide(direction);
        state = b(direction, state);
        return state;
    }

    private static NavigatorState b(Direction direction, NavigatorState state)
    {
        if (!state.Current.CarriesValue || state.Current.DistinctNodeEdges || !state.Current.HasCaretPositions)
        {
            return state;
        }

        int valueLength = (direction == Direction.Right) ? state.Current.NodeInfoValueLength : 0;
        if (state.Current.DescriptorName != "IDENTIFIER")
        {
            return state.ChangeValueRange(valueLength);
        }

        return state.ChangeValueRangeAndInsertionType(valueLength, NavigatorState.DefaultCaretInsertionType(state.Current, valueLength));
    }

    public static bool a(Direction direction, MathNode node)
    {
        return c(direction, node.ContainerRoot).e() == node;
    }

    public static bool a(Direction direction, NavigatorState state)
    {
        if (a(direction, state.Current))
        {
            if (state.WhatSideOfTheNodeIsTheCaret() != direction)
            {
                return state.Current.IsPlaceholder;
            }

            return true;
        }

        return false;
    }

    public bool a(NavigatorState state, Direction direction)
    {
        int index = a(state);
        if (index < 0)
        {
            return false;
        }

        int currentIndex = a(f());
        if (direction == Direction.Right && currentIndex < index)
        {
            return true;
        }

        if (direction == Direction.Left && currentIndex > index)
        {
            return true;
        }

        return false;
    }

    private int a(NavigatorState state)
    {
        state = state.ChangeEnterSide(Direction.Indeterminate);
        state = state.ChangeValueRange(null);
        return a_.IndexOf(state);
    }

    private static List<NavigatorState> a(MathNode node)
    {
        List<NavigatorState> states = new List<NavigatorState>();
        f(node, states);
        return states;
    }

    private static void f(MathNode node, List<NavigatorState> states)
    {
        if (node.IsRoot)
        {
            foreach (MathNode child in node.Children)
            {
                f(child, states);
            }

            return;
        }

        switch (node.Fixity)
        {
            case Fixity.None:
                states.Add(new NavigatorState(node));
                if (node.DistinctNodeEdges || node.IsLeafOperator)
                {
                    if (node.AllowCaretOnRight)
                    {
                        states.Add(new NavigatorState(node, Direction.Right));
                    }

                    if (node.AllowCaretOnLeft)
                    {
                        states.Insert(states.Count - 2, new NavigatorState(node, Direction.Left));
                    }
                }

                return;
            case Fixity.Infix:
                e(node, states);
                break;
            case Fixity.Prefix:
                d(node, states);
                break;
            case Fixity.Suffix:
                c(node, states);
                break;
            case Fixity.Outfix:
                b(node, states);
                break;
            case Fixity.Special:
                a(node, states);
                break;
        }
    }

    [SkipLocalsInit]
    private static void e(MathNode node, List<NavigatorState> states)
    {
        if (node.IsContainerSlot(0) || node.AllowCaretOnLeft)
        {
            states.Add(new NavigatorState(node, Direction.Left));
        }

        f(node[0], states);
        if (!node.RestrictFromNavigation)
        {
            states.Add(new NavigatorState(node));
        }

        f(node[1], states);
        if (node.IsContainerSlot(1) || node.AllowCaretOnRight)
        {
            states.Add(new NavigatorState(node, Direction.Right));
        }
    }

    [SkipLocalsInit]
    private static void d(MathNode node, List<NavigatorState> states)
    {
        states.Add(new NavigatorState(node, Direction.Left));
        states.Add(new NavigatorState(node, Direction.Indeterminate));
        f(node[0], states);
        if (node.IsContainerSlot(0) || node.AllowCaretOnRight)
        {
            states.Add(new NavigatorState(node, Direction.Right));
        }
    }

    [SkipLocalsInit]
    private static void c(MathNode node, List<NavigatorState> states)
    {
        if (node.IsContainerSlot(0) || node.AllowCaretOnLeft)
        {
            states.Add(new NavigatorState(node, Direction.Left));
        }

        f(node[0], states);
        states.Add(new NavigatorState(node, Direction.Indeterminate));
        states.Add(new NavigatorState(node, Direction.Right));
    }

    private static void b(MathNode node, List<NavigatorState> states)
    {
        if (node.PreFenceNavigatable)
        {
            if (node.AllowCaretOnLeft)
            {
                states.Add(new NavigatorState(node, Direction.Left));
            }

            states.Add(new NavigatorState(node, Direction.Indeterminate, Direction.Left));
        }

        foreach (MathNode child in node.Children)
        {
            f(child, states);
        }

        if (node.PostFenceNavigatable)
        {
            states.Add(new NavigatorState(node, Direction.Indeterminate, Direction.Right));
            if (node.AllowCaretOnRight)
            {
                states.Add(new NavigatorState(node, Direction.Right));
            }
        }
    }

    private static void a(MathNode node, List<NavigatorState> states)
    {
        if (node.AllowCaretOnLeft)
        {
            states.Add(new NavigatorState(node, Direction.Left));
        }

        int part = 0;
        for (int index = 0; index < node.ChildCount; index++)
        {
            if (part < node.NavigablePartCount && node.NavigablePartPositions[part] == index)
            {
                states.Add(new NavigatorState(node, Direction.Indeterminate, part));
                part++;
            }

            f(node.Children[index], states);
        }

        if (part < node.NavigablePartCount && node.NavigablePartPositions[part] == node.ChildCount)
        {
            states.Add(new NavigatorState(node, Direction.Indeterminate, part));
        }

        if (node.AllowCaretOnRight)
        {
            states.Add(new NavigatorState(node, Direction.Right));
        }
    }
}
