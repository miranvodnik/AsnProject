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
	// class associated with syntax rule constant-modifiers
	//

	[DataContract]
	public class	constant_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-modifiers
		{
			g_constant_modifiers_1 = 1,	// constant-modifier

			g_constant_modifiers_2 = 2,	// constant-modifiers constant-modifier

		};
		#endregion
		#region production markers associated with the syntax rule constant-modifiers

		// markers associated with production: constant-modifiers -> constant-modifier

		public enum production_marker_1 : ushort
		{
			m_constant_modifier,
			final
		};

		// markers associated with production: constant-modifiers -> constant-modifiers constant-modifier

		public enum production_marker_2 : ushort
		{
			m_constant_modifiers,
			m_constant_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule constant-modifiers

		//
		// Constructor associated with the following production(s)
		// constant-modifiers -> constant-modifier

		//

		public constant_modifiers (constant_modifier p_constant_modifier) : base ((uint) ProductionID._constant_modifiers_ID, (uint) production_kind.g_constant_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_modifier = p_constant_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// constant-modifiers -> constant-modifiers constant-modifier

		//

		public constant_modifiers (constant_modifiers p_constant_modifiers, constant_modifier p_constant_modifier) : base ((uint) ProductionID._constant_modifiers_ID, (uint) production_kind.g_constant_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_constant_modifiers = p_constant_modifiers;
			children[1] = m_constant_modifier = p_constant_modifier;
		}

		public constant_modifiers () { }

		// Copy constructor

		public constant_modifiers (constant_modifiers p_constant_modifiers) : base (p_constant_modifiers.id, p_constant_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_modifiers.appInfo;
			switch ((production_kind) p_constant_modifiers.kind)
			{
				case production_kind.g_constant_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_modifier = (p_constant_modifiers.m_constant_modifier != null) ? new constant_modifier (p_constant_modifiers.m_constant_modifier) : null) != null) m_constant_modifier.parent = this;
					break;
				case production_kind.g_constant_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_constant_modifiers = (p_constant_modifiers.m_constant_modifiers != null) ? new constant_modifiers (p_constant_modifiers.m_constant_modifiers) : null) != null) m_constant_modifiers.parent = this;
					if ((children [1] = m_constant_modifier = (p_constant_modifiers.m_constant_modifier != null) ? new constant_modifier (p_constant_modifiers.m_constant_modifier) : null) != null) m_constant_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_constant_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-modifiers

		// Content changing function(s) associated with production(s) of syntax rule constant-modifiers

		//
		// Content changing function associated with following production(s)
		// constant-modifiers -> constant-modifier

		//

		public void change(constant_modifier p_constant_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_modifier = p_constant_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constant-modifiers -> constant-modifiers constant-modifier

		//

		public void change(constant_modifiers p_constant_modifiers, constant_modifier p_constant_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_constant_modifiers = p_constant_modifiers;
			children [1] = m_constant_modifier = p_constant_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_constant_modifier != null) && node.m_constant_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-modifiers

		//
		// emit production tree node associated with any production of syntax rule constant-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constant_modifiers_1:
						// emit syntax tree node associated with production
						// constant-modifiers: constant-modifier

						s += " " + node.m_constant_modifier.Emit (depth - 1);
						break;
					case production_kind.g_constant_modifiers_2:
						// emit syntax tree node associated with production
						// constant-modifiers: constant-modifiers constant-modifier

						s += " " + node.m_constant_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "constant_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_constant_modifiers_1:
						// emit syntax tree node associated with production
						// constant-modifiers: constant-modifier

						str += node.m_constant_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_constant_modifiers_2:
						// emit syntax tree node associated with production
						// constant-modifiers: constant-modifiers constant-modifier

						str += ' ';
						str += node.m_constant_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					constant_modifiers.production_kind kind = (constant_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case constant_modifiers.production_kind.g_constant_modifiers_1:
							// traverse syntax tree node associated with production
							// constant-modifiers: constant-modifier

							node.m_constant_modifier.Visit (visitor, appData);
							break;
						case constant_modifiers.production_kind.g_constant_modifiers_2:
							// traverse syntax tree node associated with production
							// constant-modifiers: constant-modifiers constant-modifier

							node.m_constant_modifier.Visit (visitor, appData);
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
			for (constant_modifiers node = this; node != null; node = node.m_constant_modifiers)
			{
				node.parent = parent;
				node.m_constant_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule constant-modifiers
		//

		public void _init ()
		{
			m_constant_modifier = null;
			m_constant_modifiers = null;
		}

		public delegate object IteratorDelegate (constant_modifiers p_constant_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<constant_modifiers> stack = new Stack<constant_modifiers> ();
			constant_modifiers p_constant_modifiers;
			for (p_constant_modifiers = this; p_constant_modifiers != null; p_constant_modifiers = p_constant_modifiers.m_constant_modifiers)
				stack.Push (p_constant_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-modifiers

		// counter of all nodes associated with syntax rule constant-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-modifiers
		[DataMember (Name = "m_constant_modifier")] public constant_modifier m_constant_modifier { get; private set; }
		[DataMember (Name = "m_constant_modifiers")] public constant_modifiers m_constant_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-modifiers

		// delegate function (callback) prototype associated with syntax rule constant-modifiers
		public delegate bool constant_modifiers_Callback (SyntaxTreeCallbackReason reason, constant_modifiers.production_kind kind, constant_modifiers p_constant_modifiers);

		// event associated with syntax rule constant-modifiers
		public event constant_modifiers_Callback constant_modifiers_Event;

		// event trigger associated with syntax rule constant-modifiers
		public bool Raise_constant_modifiers_Event (SyntaxTreeCallbackReason reason, constant_modifiers.production_kind kind, constant_modifiers p_constant_modifiers)
		{
			bool? status = constant_modifiers_Event?.Invoke (reason, kind, p_constant_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers
		//

		public void Traverse (constant_modifiers p_constant_modifiers)
		{
			if (p_constant_modifiers.isLocked())
				return;
			if (Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (constant_modifiers.production_kind) p_constant_modifiers.kind, p_constant_modifiers))
				p_constant_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					constant_modifiers.production_kind kind = (constant_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case constant_modifiers.production_kind.g_constant_modifiers_1:
								// traverse syntax tree node associated with production
								// constant-modifiers: constant-modifier

								if (Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constant_modifier);
								node.turn_inc ();
								Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case constant_modifiers.production_kind.g_constant_modifiers_2:
								// traverse syntax tree node associated with production
								// constant-modifiers: constant-modifiers constant-modifier

								if (Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_constant_modifier);
								node.turn_inc ();
								Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (constant_modifiers.production_kind) p_constant_modifiers.kind, p_constant_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers
		//

		public void TraverseCommon (constant_modifiers p_constant_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_constant_modifiers.kind, p_constant_modifiers))
				p_constant_modifiers.Iterate (null, (node, appData) =>
				{
					constant_modifiers.production_kind kind = (constant_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case constant_modifiers.production_kind.g_constant_modifiers_1:
							// traverse syntax tree node associated with production
							// constant-modifiers: constant-modifier

							TraverseCommon (node.m_constant_modifier);
							break;
						case constant_modifiers.production_kind.g_constant_modifiers_2:
							// traverse syntax tree node associated with production
							// constant-modifiers: constant-modifiers constant-modifier

							TraverseCommon (node.m_constant_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_constant_modifiers.kind, p_constant_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-modifiers

		//
		// create syntax tree node associated with production
		// constant-modifiers: constant-modifier

		//

		public constant_modifiers constant_modifiers_1 (constant_modifier p_constant_modifier)
		{
			constant_modifiers p_constant_modifiers_ref = new constant_modifiers(p_constant_modifier);
			p_constant_modifier.parent = p_constant_modifiers_ref;
			Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_modifiers.production_kind.g_constant_modifiers_1, p_constant_modifiers_ref);
			return p_constant_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// constant-modifiers: constant-modifiers constant-modifier

		//

		public constant_modifiers constant_modifiers_2 (constant_modifiers p_constant_modifiers, constant_modifier p_constant_modifier)
		{
			constant_modifiers p_constant_modifiers_ref = new constant_modifiers(p_constant_modifiers, p_constant_modifier);
			p_constant_modifiers.parent = p_constant_modifiers_ref;
			p_constant_modifier.parent = p_constant_modifiers_ref;
			Raise_constant_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_modifiers.production_kind.g_constant_modifiers_2, p_constant_modifiers_ref);
			return p_constant_modifiers_ref;
		}
		#endregion
	};
}
