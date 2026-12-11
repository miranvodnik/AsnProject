//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule delegate-modifiers
	//

	[DataContract]
	public class	delegate_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule delegate-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule delegate-modifiers
		{
			g_delegate_modifiers_1 = 1,	// delegate-modifier

			g_delegate_modifiers_2 = 2,	// delegate-modifiers delegate-modifier

		};
		#endregion
		#region production markers associated with the syntax rule delegate-modifiers

		// markers associated with production: delegate-modifiers -> delegate-modifier

		public enum production_marker_1 : ushort
		{
			m_delegate_modifier,
			final
		};

		// markers associated with production: delegate-modifiers -> delegate-modifiers delegate-modifier

		public enum production_marker_2 : ushort
		{
			m_delegate_modifiers,
			m_delegate_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule delegate-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule delegate-modifiers

		//
		// Constructor associated with the following production(s)
		// delegate-modifiers -> delegate-modifier

		//

		public delegate_modifiers (delegate_modifier p_delegate_modifier) : base ((uint) ProductionID._delegate_modifiers_ID, (uint) production_kind.g_delegate_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_modifier = p_delegate_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// delegate-modifiers -> delegate-modifiers delegate-modifier

		//

		public delegate_modifiers (delegate_modifiers p_delegate_modifiers, delegate_modifier p_delegate_modifier) : base ((uint) ProductionID._delegate_modifiers_ID, (uint) production_kind.g_delegate_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_delegate_modifiers = p_delegate_modifiers;
			children[1] = m_delegate_modifier = p_delegate_modifier;
		}

		public delegate_modifiers () { }

		// Copy constructor

		public delegate_modifiers (delegate_modifiers p_delegate_modifiers) : base (p_delegate_modifiers.id, p_delegate_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_delegate_modifiers.appInfo;
			switch ((production_kind) p_delegate_modifiers.kind)
			{
				case production_kind.g_delegate_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_modifier = (p_delegate_modifiers.m_delegate_modifier != null) ? new delegate_modifier (p_delegate_modifiers.m_delegate_modifier) : null) != null) m_delegate_modifier.parent = this;
					break;
				case production_kind.g_delegate_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_delegate_modifiers = (p_delegate_modifiers.m_delegate_modifiers != null) ? new delegate_modifiers (p_delegate_modifiers.m_delegate_modifiers) : null) != null) m_delegate_modifiers.parent = this;
					if ((children [1] = m_delegate_modifier = (p_delegate_modifiers.m_delegate_modifier != null) ? new delegate_modifier (p_delegate_modifiers.m_delegate_modifier) : null) != null) m_delegate_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "delegate_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new delegate_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_delegate_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule delegate-modifiers

		// Content changing function(s) associated with production(s) of syntax rule delegate-modifiers

		//
		// Content changing function associated with following production(s)
		// delegate-modifiers -> delegate-modifier

		//

		public void change(delegate_modifier p_delegate_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_modifier = p_delegate_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// delegate-modifiers -> delegate-modifiers delegate-modifier

		//

		public void change(delegate_modifiers p_delegate_modifiers, delegate_modifier p_delegate_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_delegate_modifiers = p_delegate_modifiers;
			children [1] = m_delegate_modifier = p_delegate_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule delegate-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_delegate_modifier != null) && node.m_delegate_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule delegate-modifiers

		//
		// emit production tree node associated with any production of syntax rule delegate-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_delegate_modifiers_1:
						// emit syntax tree node associated with production
						// delegate-modifiers: delegate-modifier

						s += " " + node.m_delegate_modifier.Emit (depth - 1);
						break;
					case production_kind.g_delegate_modifiers_2:
						// emit syntax tree node associated with production
						// delegate-modifiers: delegate-modifiers delegate-modifier

						s += " " + node.m_delegate_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule delegate-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "delegate_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_delegate_modifiers_1:
						// emit syntax tree node associated with production
						// delegate-modifiers: delegate-modifier

						str += node.m_delegate_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_delegate_modifiers_2:
						// emit syntax tree node associated with production
						// delegate-modifiers: delegate-modifiers delegate-modifier

						str += ' ';
						str += node.m_delegate_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule delegate-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					delegate_modifiers.production_kind kind = (delegate_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case delegate_modifiers.production_kind.g_delegate_modifiers_1:
							// traverse syntax tree node associated with production
							// delegate-modifiers: delegate-modifier

							node.m_delegate_modifier.Visit (visitor, appData);
							break;
						case delegate_modifiers.production_kind.g_delegate_modifiers_2:
							// traverse syntax tree node associated with production
							// delegate-modifiers: delegate-modifiers delegate-modifier

							node.m_delegate_modifier.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (delegate_modifiers node = this; node != null; node = node.m_delegate_modifiers)
			{
				node.parent = parent;
				node.m_delegate_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule delegate-modifiers
		//

		public void _init ()
		{
			m_delegate_modifier = null;
			m_delegate_modifiers = null;
		}

		public delegate object IteratorDelegate (delegate_modifiers p_delegate_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<delegate_modifiers> stack = new Stack<delegate_modifiers> ();
			delegate_modifiers p_delegate_modifiers;
			for (p_delegate_modifiers = this; p_delegate_modifiers != null; p_delegate_modifiers = p_delegate_modifiers.m_delegate_modifiers)
				stack.Push (p_delegate_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule delegate-modifiers

		// counter of all nodes associated with syntax rule delegate-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule delegate-modifiers
		[DataMember (Name = "m_delegate_modifier")] public delegate_modifier m_delegate_modifier { get; private set; }
		[DataMember (Name = "m_delegate_modifiers")] public delegate_modifiers m_delegate_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule delegate-modifiers

		// delegate function (callback) prototype associated with syntax rule delegate-modifiers
		public delegate bool delegate_modifiers_Callback (SyntaxTreeCallbackReason reason, delegate_modifiers.production_kind kind, delegate_modifiers p_delegate_modifiers);

		// event associated with syntax rule delegate-modifiers
		public event delegate_modifiers_Callback delegate_modifiers_Event;

		// event trigger associated with syntax rule delegate-modifiers
		public bool Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason reason, delegate_modifiers.production_kind kind, delegate_modifiers p_delegate_modifiers)
		{
			bool? status = delegate_modifiers_Event?.Invoke (reason, kind, p_delegate_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule delegate-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers
		//

		public void Traverse (delegate_modifiers p_delegate_modifiers)
		{
			if (p_delegate_modifiers.isLocked())
				return;
			if (Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (delegate_modifiers.production_kind) p_delegate_modifiers.kind, p_delegate_modifiers))
				p_delegate_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					delegate_modifiers.production_kind kind = (delegate_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case delegate_modifiers.production_kind.g_delegate_modifiers_1:
								// traverse syntax tree node associated with production
								// delegate-modifiers: delegate-modifier

								if (Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_delegate_modifier);
								node.turn_inc ();
								Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case delegate_modifiers.production_kind.g_delegate_modifiers_2:
								// traverse syntax tree node associated with production
								// delegate-modifiers: delegate-modifiers delegate-modifier

								if (Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_delegate_modifier);
								node.turn_inc ();
								Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (delegate_modifiers.production_kind) p_delegate_modifiers.kind, p_delegate_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers
		//

		public void TraverseCommon (delegate_modifiers p_delegate_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_delegate_modifiers.kind, p_delegate_modifiers))
				p_delegate_modifiers.Iterate (null, (node, appData) =>
				{
					delegate_modifiers.production_kind kind = (delegate_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case delegate_modifiers.production_kind.g_delegate_modifiers_1:
							// traverse syntax tree node associated with production
							// delegate-modifiers: delegate-modifier

							TraverseCommon (node.m_delegate_modifier);
							break;
						case delegate_modifiers.production_kind.g_delegate_modifiers_2:
							// traverse syntax tree node associated with production
							// delegate-modifiers: delegate-modifiers delegate-modifier

							TraverseCommon (node.m_delegate_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_delegate_modifiers.kind, p_delegate_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule delegate-modifiers

		//
		// create syntax tree node associated with production
		// delegate-modifiers: delegate-modifier

		//

		public delegate_modifiers delegate_modifiers_1 (delegate_modifier p_delegate_modifier)
		{
			delegate_modifiers p_delegate_modifiers_ref = new delegate_modifiers(p_delegate_modifier);
			p_delegate_modifier.parent = p_delegate_modifiers_ref;
			Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_modifiers.production_kind.g_delegate_modifiers_1, p_delegate_modifiers_ref);
			return p_delegate_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// delegate-modifiers: delegate-modifiers delegate-modifier

		//

		public delegate_modifiers delegate_modifiers_2 (delegate_modifiers p_delegate_modifiers, delegate_modifier p_delegate_modifier)
		{
			delegate_modifiers p_delegate_modifiers_ref = new delegate_modifiers(p_delegate_modifiers, p_delegate_modifier);
			p_delegate_modifiers.parent = p_delegate_modifiers_ref;
			p_delegate_modifier.parent = p_delegate_modifiers_ref;
			Raise_delegate_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_modifiers.production_kind.g_delegate_modifiers_2, p_delegate_modifiers_ref);
			return p_delegate_modifiers_ref;
		}
		#endregion
	};
}
