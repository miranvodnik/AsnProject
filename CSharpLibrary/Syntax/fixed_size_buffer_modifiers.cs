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
	// class associated with syntax rule fixed-size-buffer-modifiers
	//

	[DataContract]
	public class	fixed_size_buffer_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-size-buffer-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-size-buffer-modifiers
		{
			g_fixed_size_buffer_modifiers_1 = 1,	// fixed-size-buffer-modifier

			g_fixed_size_buffer_modifiers_2 = 2,	// fixed-size-buffer-modifiers fixed-size-buffer-modifier

		};
		#endregion
		#region production markers associated with the syntax rule fixed-size-buffer-modifiers

		// markers associated with production: fixed-size-buffer-modifiers -> fixed-size-buffer-modifier

		public enum production_marker_1 : ushort
		{
			m_fixed_size_buffer_modifier,
			final
		};

		// markers associated with production: fixed-size-buffer-modifiers -> fixed-size-buffer-modifiers fixed-size-buffer-modifier

		public enum production_marker_2 : ushort
		{
			m_fixed_size_buffer_modifiers,
			m_fixed_size_buffer_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-size-buffer-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-size-buffer-modifiers

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-modifiers -> fixed-size-buffer-modifier

		//

		public fixed_size_buffer_modifiers (fixed_size_buffer_modifier p_fixed_size_buffer_modifier) : base ((uint) ProductionID._fixed_size_buffer_modifiers_ID, (uint) production_kind.g_fixed_size_buffer_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_size_buffer_modifier = p_fixed_size_buffer_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-modifiers -> fixed-size-buffer-modifiers fixed-size-buffer-modifier

		//

		public fixed_size_buffer_modifiers (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers, fixed_size_buffer_modifier p_fixed_size_buffer_modifier) : base ((uint) ProductionID._fixed_size_buffer_modifiers_ID, (uint) production_kind.g_fixed_size_buffer_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_fixed_size_buffer_modifiers = p_fixed_size_buffer_modifiers;
			children[1] = m_fixed_size_buffer_modifier = p_fixed_size_buffer_modifier;
		}

		public fixed_size_buffer_modifiers () { }

		// Copy constructor

		public fixed_size_buffer_modifiers (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers) : base (p_fixed_size_buffer_modifiers.id, p_fixed_size_buffer_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_size_buffer_modifiers.appInfo;
			switch ((production_kind) p_fixed_size_buffer_modifiers.kind)
			{
				case production_kind.g_fixed_size_buffer_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_size_buffer_modifier = (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifier != null) ? new fixed_size_buffer_modifier (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifier) : null) != null) m_fixed_size_buffer_modifier.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_fixed_size_buffer_modifiers = (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifiers != null) ? new fixed_size_buffer_modifiers (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifiers) : null) != null) m_fixed_size_buffer_modifiers.parent = this;
					if ((children [1] = m_fixed_size_buffer_modifier = (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifier != null) ? new fixed_size_buffer_modifier (p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifier) : null) != null) m_fixed_size_buffer_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_size_buffer_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_size_buffer_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_fixed_size_buffer_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-size-buffer-modifiers

		// Content changing function(s) associated with production(s) of syntax rule fixed-size-buffer-modifiers

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-modifiers -> fixed-size-buffer-modifier

		//

		public void change(fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_size_buffer_modifier = p_fixed_size_buffer_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-modifiers -> fixed-size-buffer-modifiers fixed-size-buffer-modifier

		//

		public void change(fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers, fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_fixed_size_buffer_modifiers = p_fixed_size_buffer_modifiers;
			children [1] = m_fixed_size_buffer_modifier = p_fixed_size_buffer_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-size-buffer-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_fixed_size_buffer_modifier != null) && node.m_fixed_size_buffer_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-size-buffer-modifiers

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_size_buffer_modifiers_1:
						// emit syntax tree node associated with production
						// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

						s += " " + node.m_fixed_size_buffer_modifier.Emit (depth - 1);
						break;
					case production_kind.g_fixed_size_buffer_modifiers_2:
						// emit syntax tree node associated with production
						// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

						s += " " + node.m_fixed_size_buffer_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "fixed_size_buffer_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_size_buffer_modifiers_1:
						// emit syntax tree node associated with production
						// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

						str += node.m_fixed_size_buffer_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_fixed_size_buffer_modifiers_2:
						// emit syntax tree node associated with production
						// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

						str += ' ';
						str += node.m_fixed_size_buffer_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-size-buffer-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					fixed_size_buffer_modifiers.production_kind kind = (fixed_size_buffer_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_1:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

							node.m_fixed_size_buffer_modifier.Visit (visitor, appData);
							break;
						case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_2:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

							node.m_fixed_size_buffer_modifier.Visit (visitor, appData);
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
			for (fixed_size_buffer_modifiers node = this; node != null; node = node.m_fixed_size_buffer_modifiers)
			{
				node.parent = parent;
				node.m_fixed_size_buffer_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule fixed-size-buffer-modifiers
		//

		public void _init ()
		{
			m_fixed_size_buffer_modifier = null;
			m_fixed_size_buffer_modifiers = null;
		}

		public delegate object IteratorDelegate (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<fixed_size_buffer_modifiers> stack = new Stack<fixed_size_buffer_modifiers> ();
			fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers;
			for (p_fixed_size_buffer_modifiers = this; p_fixed_size_buffer_modifiers != null; p_fixed_size_buffer_modifiers = p_fixed_size_buffer_modifiers.m_fixed_size_buffer_modifiers)
				stack.Push (p_fixed_size_buffer_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-size-buffer-modifiers

		// counter of all nodes associated with syntax rule fixed-size-buffer-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-size-buffer-modifiers
		[DataMember (Name = "m_fixed_size_buffer_modifier")] public fixed_size_buffer_modifier m_fixed_size_buffer_modifier { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_modifiers")] public fixed_size_buffer_modifiers m_fixed_size_buffer_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-size-buffer-modifiers

		// delegate function (callback) prototype associated with syntax rule fixed-size-buffer-modifiers
		public delegate bool fixed_size_buffer_modifiers_Callback (SyntaxTreeCallbackReason reason, fixed_size_buffer_modifiers.production_kind kind, fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers);

		// event associated with syntax rule fixed-size-buffer-modifiers
		public event fixed_size_buffer_modifiers_Callback fixed_size_buffer_modifiers_Event;

		// event trigger associated with syntax rule fixed-size-buffer-modifiers
		public bool Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason reason, fixed_size_buffer_modifiers.production_kind kind, fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers)
		{
			bool? status = fixed_size_buffer_modifiers_Event?.Invoke (reason, kind, p_fixed_size_buffer_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-size-buffer-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifiers
		//

		public void Traverse (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers)
		{
			if (p_fixed_size_buffer_modifiers.isLocked())
				return;
			if (Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (fixed_size_buffer_modifiers.production_kind) p_fixed_size_buffer_modifiers.kind, p_fixed_size_buffer_modifiers))
				p_fixed_size_buffer_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					fixed_size_buffer_modifiers.production_kind kind = (fixed_size_buffer_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_1:
								// traverse syntax tree node associated with production
								// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

								if (Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_size_buffer_modifier);
								node.turn_inc ();
								Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_2:
								// traverse syntax tree node associated with production
								// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

								if (Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_size_buffer_modifier);
								node.turn_inc ();
								Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (fixed_size_buffer_modifiers.production_kind) p_fixed_size_buffer_modifiers.kind, p_fixed_size_buffer_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifiers
		//

		public void TraverseCommon (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_fixed_size_buffer_modifiers.kind, p_fixed_size_buffer_modifiers))
				p_fixed_size_buffer_modifiers.Iterate (null, (node, appData) =>
				{
					fixed_size_buffer_modifiers.production_kind kind = (fixed_size_buffer_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_1:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

							TraverseCommon (node.m_fixed_size_buffer_modifier);
							break;
						case fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_2:
							// traverse syntax tree node associated with production
							// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

							TraverseCommon (node.m_fixed_size_buffer_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_fixed_size_buffer_modifiers.kind, p_fixed_size_buffer_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-size-buffer-modifiers

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifiers: fixed-size-buffer-modifier

		//

		public fixed_size_buffer_modifiers fixed_size_buffer_modifiers_1 (fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers_ref = new fixed_size_buffer_modifiers(p_fixed_size_buffer_modifier);
			p_fixed_size_buffer_modifier.parent = p_fixed_size_buffer_modifiers_ref;
			Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_1, p_fixed_size_buffer_modifiers_ref);
			return p_fixed_size_buffer_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifiers: fixed-size-buffer-modifiers fixed-size-buffer-modifier

		//

		public fixed_size_buffer_modifiers fixed_size_buffer_modifiers_2 (fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers, fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			fixed_size_buffer_modifiers p_fixed_size_buffer_modifiers_ref = new fixed_size_buffer_modifiers(p_fixed_size_buffer_modifiers, p_fixed_size_buffer_modifier);
			p_fixed_size_buffer_modifiers.parent = p_fixed_size_buffer_modifiers_ref;
			p_fixed_size_buffer_modifier.parent = p_fixed_size_buffer_modifiers_ref;
			Raise_fixed_size_buffer_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifiers.production_kind.g_fixed_size_buffer_modifiers_2, p_fixed_size_buffer_modifiers_ref);
			return p_fixed_size_buffer_modifiers_ref;
		}
		#endregion
	};
}
