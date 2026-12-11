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
	// class associated with syntax rule operator-modifiers
	//

	[DataContract]
	public class	operator_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule operator-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule operator-modifiers
		{
			g_operator_modifiers_1 = 1,	// operator-modifier

			g_operator_modifiers_2 = 2,	// operator-modifiers operator-modifier

		};
		#endregion
		#region production markers associated with the syntax rule operator-modifiers

		// markers associated with production: operator-modifiers -> operator-modifier

		public enum production_marker_1 : ushort
		{
			m_operator_modifier,
			final
		};

		// markers associated with production: operator-modifiers -> operator-modifiers operator-modifier

		public enum production_marker_2 : ushort
		{
			m_operator_modifiers,
			m_operator_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule operator-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule operator-modifiers

		//
		// Constructor associated with the following production(s)
		// operator-modifiers -> operator-modifier

		//

		public operator_modifiers (operator_modifier p_operator_modifier) : base ((uint) ProductionID._operator_modifiers_ID, (uint) production_kind.g_operator_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_operator_modifier = p_operator_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// operator-modifiers -> operator-modifiers operator-modifier

		//

		public operator_modifiers (operator_modifiers p_operator_modifiers, operator_modifier p_operator_modifier) : base ((uint) ProductionID._operator_modifiers_ID, (uint) production_kind.g_operator_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_operator_modifiers = p_operator_modifiers;
			children[1] = m_operator_modifier = p_operator_modifier;
		}

		public operator_modifiers () { }

		// Copy constructor

		public operator_modifiers (operator_modifiers p_operator_modifiers) : base (p_operator_modifiers.id, p_operator_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_operator_modifiers.appInfo;
			switch ((production_kind) p_operator_modifiers.kind)
			{
				case production_kind.g_operator_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_operator_modifier = (p_operator_modifiers.m_operator_modifier != null) ? new operator_modifier (p_operator_modifiers.m_operator_modifier) : null) != null) m_operator_modifier.parent = this;
					break;
				case production_kind.g_operator_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_operator_modifiers = (p_operator_modifiers.m_operator_modifiers != null) ? new operator_modifiers (p_operator_modifiers.m_operator_modifiers) : null) != null) m_operator_modifiers.parent = this;
					if ((children [1] = m_operator_modifier = (p_operator_modifiers.m_operator_modifier != null) ? new operator_modifier (p_operator_modifiers.m_operator_modifier) : null) != null) m_operator_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "operator_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new operator_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_operator_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule operator-modifiers

		// Content changing function(s) associated with production(s) of syntax rule operator-modifiers

		//
		// Content changing function associated with following production(s)
		// operator-modifiers -> operator-modifier

		//

		public void change(operator_modifier p_operator_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_operator_modifier = p_operator_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-modifiers -> operator-modifiers operator-modifier

		//

		public void change(operator_modifiers p_operator_modifiers, operator_modifier p_operator_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_operator_modifiers = p_operator_modifiers;
			children [1] = m_operator_modifier = p_operator_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule operator-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_operator_modifier != null) && node.m_operator_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule operator-modifiers

		//
		// emit production tree node associated with any production of syntax rule operator-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_operator_modifiers_1:
						// emit syntax tree node associated with production
						// operator-modifiers: operator-modifier

						s += " " + node.m_operator_modifier.Emit (depth - 1);
						break;
					case production_kind.g_operator_modifiers_2:
						// emit syntax tree node associated with production
						// operator-modifiers: operator-modifiers operator-modifier

						s += " " + node.m_operator_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule operator-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "operator_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_operator_modifiers_1:
						// emit syntax tree node associated with production
						// operator-modifiers: operator-modifier

						str += node.m_operator_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_operator_modifiers_2:
						// emit syntax tree node associated with production
						// operator-modifiers: operator-modifiers operator-modifier

						str += ' ';
						str += node.m_operator_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule operator-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					operator_modifiers.production_kind kind = (operator_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case operator_modifiers.production_kind.g_operator_modifiers_1:
							// traverse syntax tree node associated with production
							// operator-modifiers: operator-modifier

							node.m_operator_modifier.Visit (visitor, appData);
							break;
						case operator_modifiers.production_kind.g_operator_modifiers_2:
							// traverse syntax tree node associated with production
							// operator-modifiers: operator-modifiers operator-modifier

							node.m_operator_modifier.Visit (visitor, appData);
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
			for (operator_modifiers node = this; node != null; node = node.m_operator_modifiers)
			{
				node.parent = parent;
				node.m_operator_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule operator-modifiers
		//

		public void _init ()
		{
			m_operator_modifier = null;
			m_operator_modifiers = null;
		}

		public delegate object IteratorDelegate (operator_modifiers p_operator_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<operator_modifiers> stack = new Stack<operator_modifiers> ();
			operator_modifiers p_operator_modifiers;
			for (p_operator_modifiers = this; p_operator_modifiers != null; p_operator_modifiers = p_operator_modifiers.m_operator_modifiers)
				stack.Push (p_operator_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule operator-modifiers

		// counter of all nodes associated with syntax rule operator-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule operator-modifiers
		[DataMember (Name = "m_operator_modifier")] public operator_modifier m_operator_modifier { get; private set; }
		[DataMember (Name = "m_operator_modifiers")] public operator_modifiers m_operator_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule operator-modifiers

		// delegate function (callback) prototype associated with syntax rule operator-modifiers
		public delegate bool operator_modifiers_Callback (SyntaxTreeCallbackReason reason, operator_modifiers.production_kind kind, operator_modifiers p_operator_modifiers);

		// event associated with syntax rule operator-modifiers
		public event operator_modifiers_Callback operator_modifiers_Event;

		// event trigger associated with syntax rule operator-modifiers
		public bool Raise_operator_modifiers_Event (SyntaxTreeCallbackReason reason, operator_modifiers.production_kind kind, operator_modifiers p_operator_modifiers)
		{
			bool? status = operator_modifiers_Event?.Invoke (reason, kind, p_operator_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule operator-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifiers
		//

		public void Traverse (operator_modifiers p_operator_modifiers)
		{
			if (p_operator_modifiers.isLocked())
				return;
			if (Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (operator_modifiers.production_kind) p_operator_modifiers.kind, p_operator_modifiers))
				p_operator_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					operator_modifiers.production_kind kind = (operator_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case operator_modifiers.production_kind.g_operator_modifiers_1:
								// traverse syntax tree node associated with production
								// operator-modifiers: operator-modifier

								if (Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_operator_modifier);
								node.turn_inc ();
								Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case operator_modifiers.production_kind.g_operator_modifiers_2:
								// traverse syntax tree node associated with production
								// operator-modifiers: operator-modifiers operator-modifier

								if (Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_operator_modifier);
								node.turn_inc ();
								Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (operator_modifiers.production_kind) p_operator_modifiers.kind, p_operator_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifiers
		//

		public void TraverseCommon (operator_modifiers p_operator_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_operator_modifiers.kind, p_operator_modifiers))
				p_operator_modifiers.Iterate (null, (node, appData) =>
				{
					operator_modifiers.production_kind kind = (operator_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case operator_modifiers.production_kind.g_operator_modifiers_1:
							// traverse syntax tree node associated with production
							// operator-modifiers: operator-modifier

							TraverseCommon (node.m_operator_modifier);
							break;
						case operator_modifiers.production_kind.g_operator_modifiers_2:
							// traverse syntax tree node associated with production
							// operator-modifiers: operator-modifiers operator-modifier

							TraverseCommon (node.m_operator_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_operator_modifiers.kind, p_operator_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule operator-modifiers

		//
		// create syntax tree node associated with production
		// operator-modifiers: operator-modifier

		//

		public operator_modifiers operator_modifiers_1 (operator_modifier p_operator_modifier)
		{
			operator_modifiers p_operator_modifiers_ref = new operator_modifiers(p_operator_modifier);
			p_operator_modifier.parent = p_operator_modifiers_ref;
			Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifiers.production_kind.g_operator_modifiers_1, p_operator_modifiers_ref);
			return p_operator_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-modifiers: operator-modifiers operator-modifier

		//

		public operator_modifiers operator_modifiers_2 (operator_modifiers p_operator_modifiers, operator_modifier p_operator_modifier)
		{
			operator_modifiers p_operator_modifiers_ref = new operator_modifiers(p_operator_modifiers, p_operator_modifier);
			p_operator_modifiers.parent = p_operator_modifiers_ref;
			p_operator_modifier.parent = p_operator_modifiers_ref;
			Raise_operator_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifiers.production_kind.g_operator_modifiers_2, p_operator_modifiers_ref);
			return p_operator_modifiers_ref;
		}
		#endregion
	};
}
