using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;

namespace Quire.Native.PtcEquationEditor;

internal partial class bp
{
    public NavigatorState a(Direction jumpDirection)
    {
        if (jumpDirection == Direction.Indeterminate)
        {
            throw new ArgumentException("Take a stand. Left or Right.", "jumpDirection");
        }

        if (a_.Current == null)
        {
            a_ = NavigatorState.Empty;
            return a_;
        }

        if (a_.Current.Parent.DescriptorName == "APPLY" || a_.Current.Parent.DescriptorName == "FUNCTION_DEFINITION")
        {
            if (a_.Current.IndexInParent == 0 && jumpDirection == Direction.Right)
            {
                a_ = new NavigatorState(a_.Current.Parent[1], Direction.Right);
                return a_;
            }

            if (a_.Current.IndexInParent == 0 && a_.WhatSideOfTheNodeIsTheCaret() != Direction.Left)
            {
                a_ = new NavigatorState(a_.Current, Direction.Indeterminate, Direction.Indeterminate, Direction.Left);
                return a_;
            }

            if (a_.Current.IndexInParent == 1 && jumpDirection == Direction.Left && a_.NodeSide != Direction.Right)
            {
                a_ = bq.c(Direction.Left, a_.Current.Parent[0]).f();
                return a_;
            }

            if (a_.Current.IndexInParent == 1 && a_.CaretSide != Direction.Right && a_.NodeSide == Direction.Indeterminate)
            {
                a_ = new NavigatorState(a_.Current.Parent[1], Direction.Right);
                return a_;
            }
        }
        else
        {
            if (a_.Current.IsInherentChildOfParent)
            {
                a_ = bq.c(jumpDirection, a_.Current.Parent).f();
                return a_;
            }

            if (a_.Current.JumpIntoChildren && a_.CaretSide == Direction.Indeterminate)
            {
                MathNode child = null;
                int operatorPartIndex = a_.OperatorPartIndex.Value;
                int partPosition = a_.Current.NavigablePartPositions[operatorPartIndex];
                int childIndex = jumpDirection == Direction.Right ? partPosition : partPosition - 1;
                if (childIndex >= 0 && childIndex < a_.Current.ChildCount)
                {
                    child = a_.Current[childIndex];
                }

                if (child != null)
                {
                    if (child.IsInherentChildOfParent)
                    {
                        int index = jumpDirection == Direction.Right ? 0 : child.ChildCount - 1;
                        child = child[index];
                    }

                    a_ = bq.c(jumpDirection, child).f();
                    return a_;
                }
            }
            else if (a_.Current.ContainerRoot.Parent.IsNary || a_.Current.ContainerRoot.Parent.JumpIntoChildren)
            {
                MathNode containerRoot = a_.Current.ContainerRoot;
                MathNode parent = containerRoot.Parent;
                int indexInParent = containerRoot.IndexInParent;
                MathNode adjacent = null;
                if (bq.a(jumpDirection, a_.Current)
                    && (a_.Current.IsPlaceholder || a_.WhatSideOfTheNodeIsTheCaret() == jumpDirection))
                {
                    int delta = jumpDirection == Direction.Right ? 1 : -1;
                    int index = indexInParent + delta;
                    if (index >= 0 && index < parent.ChildCount)
                    {
                        adjacent = parent[index];
                    }
                    else if (parent.IsInherentChildOfParent)
                    {
                        index = parent.IndexInParent + delta;
                        if (index >= 0 && index < parent.Parent.ChildCount)
                        {
                            adjacent = parent.Parent[index];
                        }
                        else
                        {
                            adjacent = parent.Parent;
                        }
                    }
                }

                if (adjacent != null)
                {
                    if (adjacent.IsInherentChildOfParent)
                    {
                        int index = jumpDirection == Direction.Right ? 0 : adjacent.ChildCount - 1;
                        adjacent = adjacent[index];
                    }

                    a_ = bq.c(jumpDirection, adjacent).f();
                    return a_;
                }
            }
        }

        switch (a_.Current.Fixity)
        {
            case Fixity.Infix:
                if (a_.Current.Associativity != Associativity.Right && a_.CaretSide == Direction.Indeterminate)
                {
                    if (jumpDirection == Direction.Right)
                    {
                        if (a_.Current.IsContainerSlot(1))
                        {
                            a_ = bq.c(Direction.Right, a_.Current).f();
                        }
                        else
                        {
                            a_ = bq.c(Direction.Right, a_.Current[1]).f();
                        }
                    }
                    else if (a_.Current.IsContainerSlot(0))
                    {
                        a_ = bq.c(Direction.Left, a_.Current).f();
                    }
                    else
                    {
                        MathNode adjacent = a_.Current[1].LeftAdjacentSubexpression(considerAssociativity: false);
                        if (adjacent == null)
                        {
                            throw new InvalidOperationException();
                        }

                        a_ = bq.c(Direction.Left, adjacent).f();
                    }

                    return a_;
                }

                break;
            case Fixity.Outfix:
                if (a_.NodeSide != Direction.Indeterminate && a_.NodeSide != jumpDirection)
                {
                    a_ = a_.ChangeNodeSide(jumpDirection);
                    a_ = a_.ChangeEnterSide(jumpDirection);
                    return a_;
                }

                if (a_.CaretSide != Direction.Indeterminate
                    && a_.CaretSide != jumpDirection
                    && a_.Current.AllowCaretOn(jumpDirection))
                {
                    a_ = a_.ChangeCaretSide(jumpDirection);
                    a_ = a_.ChangeEnterSide(jumpDirection);
                    return a_;
                }

                break;
            case Fixity.Prefix:
                if (jumpDirection == Direction.Left)
                {
                    a_ = b(a_.Current, jumpDirection);
                    return a_;
                }

                break;
            case Fixity.Suffix:
                if (jumpDirection == Direction.Right)
                {
                    a_ = b(a_.Current, jumpDirection);
                    return a_;
                }

                break;
        }

        if (a_.CaretPosition.HasValue)
        {
            if (a_.WhatSideOfTheNodeIsTheCaret() != jumpDirection)
            {
                a_ = bq.c(jumpDirection, a_.Current).f();
                return a_;
            }
        }
        else if (!a_.Current.IsPlaceholder && a_.NodeSide != jumpDirection && a_.CaretSide != jumpDirection)
        {
            a_ = bq.c(jumpDirection, a_.Current).f();
            return a_;
        }

        NavigatorState nextState = b(a_.Current, jumpDirection);
        if (nextState.Current == null)
        {
            bq navigator = new bq(a_);
            if (navigator.d(jumpDirection))
            {
                a_ = navigator.b(jumpDirection);
            }
            else
            {
                a_ = nextState;
            }
        }
        else
        {
            a_ = nextState;
        }

        return a_;
    }
}
