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
	// class associated with syntax rule event-modifiers
	//

	[DataContract]
	public class	event_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule event-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule event-modifiers
		{
			g_event_modifiers_1 = 1,	// event-modifier

			g_event_modifiers_2 = 2,	// event-modifiers event-modifier

		};
		#endregion
		#region production markers associated with the syntax rule event-modifiers

		// markers associated with production: event-modifiers -> event-modifier

		public enum production_marker_1 : ushort
		{
			m_event_modifier,
			final
		};

		// markers associated with production: event-modifiers -> event-modifiers event-modifier

		public enum production_marker_2 : ushort
		{
			m_event_modifiers,
			m_event_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule event-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule event-modifiers

		//
		// Constructor associated with the following production(s)
		// event-modifiers -> event-modifier

		//

		public event_modifiers (event_modifier p_event_modifier) : base ((uint) ProductionID._event_modifiers_ID, (uint) production_kind.g_event_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_event_modifier = p_event_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// event-modifiers -> event-modifiers event-modifier

		//

		public event_modifiers (event_modifiers p_event_modifiers, event_modifier p_event_modifier) : base ((uint) ProductionID._event_modifiers_ID, (uint) production_kind.g_event_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_event_modifiers = p_event_modifiers;
			children[1] = m_event_modifier = p_event_modifier;
		}

		public event_modifiers () { }

		// Copy constructor

		public event_modifiers (event_modifiers p_event_modifiers) : base (p_event_modifiers.id, p_event_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_event_modifiers.appInfo;
			switch ((production_kind) p_event_modifiers.kind)
			{
				case production_kind.g_event_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_event_modifier = (p_event_modifiers.m_event_modifier != null) ? new event_modifier (p_event_modifiers.m_event_modifier) : null) != null) m_event_modifier.parent = this;
					break;
				case production_kind.g_event_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_event_modifiers = (p_event_modifiers.m_event_modifiers != null) ? new event_modifiers (p_event_modifiers.m_event_modifiers) : null) != null) m_event_modifiers.parent = this;
					if ((children [1] = m_event_modifier = (p_event_modifiers.m_event_modifier != null) ? new event_modifier (p_event_modifiers.m_event_modifier) : null) != null) m_event_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "event_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new event_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_event_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule event-modifiers

		// Content changing function(s) associated with production(s) of syntax rule event-modifiers

		//
		// Content changing function associated with following production(s)
		// event-modifiers -> event-modifier

		//

		public void change(event_modifier p_event_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_event_modifier = p_event_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// event-modifiers -> event-modifiers event-modifier

		//

		public void change(event_modifiers p_event_modifiers, event_modifier p_event_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_event_modifiers = p_event_modifiers;
			children [1] = m_event_modifier = p_event_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule event-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_event_modifier != null) && node.m_event_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule event-modifiers

		//
		// emit production tree node associated with any production of syntax rule event-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_event_modifiers_1:
						// emit syntax tree node associated with production
						// event-modifiers: event-modifier

						s += " " + node.m_event_modifier.Emit (depth - 1);
						break;
					case production_kind.g_event_modifiers_2:
						// emit syntax tree node associated with production
						// event-modifiers: event-modifiers event-modifier

						s += " " + node.m_event_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule event-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "event_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_event_modifiers_1:
						// emit syntax tree node associated with production
						// event-modifiers: event-modifier

						str += node.m_event_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_event_modifiers_2:
						// emit syntax tree node associated with production
						// event-modifiers: event-modifiers event-modifier

						str += ' ';
						str += node.m_event_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule event-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					event_modifiers.production_kind kind = (event_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case event_modifiers.production_kind.g_event_modifiers_1:
							// traverse syntax tree node associated with production
							// event-modifiers: event-modifier

							node.m_event_modifier.Visit (visitor, appData);
							break;
						case event_modifiers.production_kind.g_event_modifiers_2:
							// traverse syntax tree node associated with production
							// event-modifiers: event-modifiers event-modifier

							node.m_event_modifier.Visit (visitor, appData);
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
			for (event_modifiers node = this; node != null; node = node.m_event_modifiers)
			{
				node.parent = parent;
				node.m_event_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule event-modifiers
		//

		public void _init ()
		{
			m_event_modifier = null;
			m_event_modifiers = null;
		}

		public delegate object IteratorDelegate (event_modifiers p_event_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<event_modifiers> stack = new Stack<event_modifiers> ();
			event_modifiers p_event_modifiers;
			for (p_event_modifiers = this; p_event_modifiers != null; p_event_modifiers = p_event_modifiers.m_event_modifiers)
				stack.Push (p_event_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule event-modifiers

		// counter of all nodes associated with syntax rule event-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule event-modifiers
		[DataMember (Name = "m_event_modifier")] public event_modifier m_event_modifier { get; private set; }
		[DataMember (Name = "m_event_modifiers")] public event_modifiers m_event_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule event-modifiers

		// delegate function (callback) prototype associated with syntax rule event-modifiers
		public delegate bool event_modifiers_Callback (SyntaxTreeCallbackReason reason, event_modifiers.production_kind kind, event_modifiers p_event_modifiers);

		// event associated with syntax rule event-modifiers
		public event event_modifiers_Callback event_modifiers_Event;

		// event trigger associated with syntax rule event-modifiers
		public bool Raise_event_modifiers_Event (SyntaxTreeCallbackReason reason, event_modifiers.production_kind kind, event_modifiers p_event_modifiers)
		{
			bool? status = event_modifiers_Event?.Invoke (reason, kind, p_event_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule event-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers
		//

		public void Traverse (event_modifiers p_event_modifiers)
		{
			if (p_event_modifiers.isLocked())
				return;
			if (Raise_event_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (event_modifiers.production_kind) p_event_modifiers.kind, p_event_modifiers))
				p_event_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					event_modifiers.production_kind kind = (event_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case event_modifiers.production_kind.g_event_modifiers_1:
								// traverse syntax tree node associated with production
								// event-modifiers: event-modifier

								if (Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_event_modifier);
								node.turn_inc ();
								Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case event_modifiers.production_kind.g_event_modifiers_2:
								// traverse syntax tree node associated with production
								// event-modifiers: event-modifiers event-modifier

								if (Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_event_modifier);
								node.turn_inc ();
								Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_event_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_event_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (event_modifiers.production_kind) p_event_modifiers.kind, p_event_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers
		//

		public void TraverseCommon (event_modifiers p_event_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_event_modifiers.kind, p_event_modifiers))
				p_event_modifiers.Iterate (null, (node, appData) =>
				{
					event_modifiers.production_kind kind = (event_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case event_modifiers.production_kind.g_event_modifiers_1:
							// traverse syntax tree node associated with production
							// event-modifiers: event-modifier

							TraverseCommon (node.m_event_modifier);
							break;
						case event_modifiers.production_kind.g_event_modifiers_2:
							// traverse syntax tree node associated with production
							// event-modifiers: event-modifiers event-modifier

							TraverseCommon (node.m_event_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_event_modifiers.kind, p_event_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule event-modifiers

		//
		// create syntax tree node associated with production
		// event-modifiers: event-modifier

		//

		public event_modifiers event_modifiers_1 (event_modifier p_event_modifier)
		{
			event_modifiers p_event_modifiers_ref = new event_modifiers(p_event_modifier);
			p_event_modifier.parent = p_event_modifiers_ref;
			Raise_event_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_modifiers.production_kind.g_event_modifiers_1, p_event_modifiers_ref);
			return p_event_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// event-modifiers: event-modifiers event-modifier

		//

		public event_modifiers event_modifiers_2 (event_modifiers p_event_modifiers, event_modifier p_event_modifier)
		{
			event_modifiers p_event_modifiers_ref = new event_modifiers(p_event_modifiers, p_event_modifier);
			p_event_modifiers.parent = p_event_modifiers_ref;
			p_event_modifier.parent = p_event_modifiers_ref;
			Raise_event_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_modifiers.production_kind.g_event_modifiers_2, p_event_modifiers_ref);
			return p_event_modifiers_ref;
		}
		#endregion
	};
}
