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
	// class associated with syntax rule method-modifiers
	//

	[DataContract]
	public class	method_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule method-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule method-modifiers
		{
			g_method_modifiers_1 = 1,	// method-modifier

			g_method_modifiers_2 = 2,	// method-modifiers method-modifier

		};
		#endregion
		#region production markers associated with the syntax rule method-modifiers

		// markers associated with production: method-modifiers -> method-modifier

		public enum production_marker_1 : ushort
		{
			m_method_modifier,
			final
		};

		// markers associated with production: method-modifiers -> method-modifiers method-modifier

		public enum production_marker_2 : ushort
		{
			m_method_modifiers,
			m_method_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule method-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule method-modifiers

		//
		// Constructor associated with the following production(s)
		// method-modifiers -> method-modifier

		//

		public method_modifiers (method_modifier p_method_modifier) : base ((uint) ProductionID._method_modifiers_ID, (uint) production_kind.g_method_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_method_modifier = p_method_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// method-modifiers -> method-modifiers method-modifier

		//

		public method_modifiers (method_modifiers p_method_modifiers, method_modifier p_method_modifier) : base ((uint) ProductionID._method_modifiers_ID, (uint) production_kind.g_method_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_method_modifiers = p_method_modifiers;
			children[1] = m_method_modifier = p_method_modifier;
		}

		public method_modifiers () { }

		// Copy constructor

		public method_modifiers (method_modifiers p_method_modifiers) : base (p_method_modifiers.id, p_method_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_method_modifiers.appInfo;
			switch ((production_kind) p_method_modifiers.kind)
			{
				case production_kind.g_method_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_method_modifier = (p_method_modifiers.m_method_modifier != null) ? new method_modifier (p_method_modifiers.m_method_modifier) : null) != null) m_method_modifier.parent = this;
					break;
				case production_kind.g_method_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_method_modifiers = (p_method_modifiers.m_method_modifiers != null) ? new method_modifiers (p_method_modifiers.m_method_modifiers) : null) != null) m_method_modifiers.parent = this;
					if ((children [1] = m_method_modifier = (p_method_modifiers.m_method_modifier != null) ? new method_modifier (p_method_modifiers.m_method_modifier) : null) != null) m_method_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "method_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new method_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_method_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule method-modifiers

		// Content changing function(s) associated with production(s) of syntax rule method-modifiers

		//
		// Content changing function associated with following production(s)
		// method-modifiers -> method-modifier

		//

		public void change(method_modifier p_method_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_method_modifier = p_method_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// method-modifiers -> method-modifiers method-modifier

		//

		public void change(method_modifiers p_method_modifiers, method_modifier p_method_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_method_modifiers = p_method_modifiers;
			children [1] = m_method_modifier = p_method_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule method-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_method_modifier != null) && node.m_method_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule method-modifiers

		//
		// emit production tree node associated with any production of syntax rule method-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_method_modifiers_1:
						// emit syntax tree node associated with production
						// method-modifiers: method-modifier

						s += " " + node.m_method_modifier.Emit (depth - 1);
						break;
					case production_kind.g_method_modifiers_2:
						// emit syntax tree node associated with production
						// method-modifiers: method-modifiers method-modifier

						s += " " + node.m_method_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule method-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "method_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_method_modifiers_1:
						// emit syntax tree node associated with production
						// method-modifiers: method-modifier

						str += node.m_method_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_method_modifiers_2:
						// emit syntax tree node associated with production
						// method-modifiers: method-modifiers method-modifier

						str += ' ';
						str += node.m_method_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule method-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule method-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					method_modifiers.production_kind kind = (method_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case method_modifiers.production_kind.g_method_modifiers_1:
							// traverse syntax tree node associated with production
							// method-modifiers: method-modifier

							node.m_method_modifier.Visit (visitor, appData);
							break;
						case method_modifiers.production_kind.g_method_modifiers_2:
							// traverse syntax tree node associated with production
							// method-modifiers: method-modifiers method-modifier

							node.m_method_modifier.Visit (visitor, appData);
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
			for (method_modifiers node = this; node != null; node = node.m_method_modifiers)
			{
				node.parent = parent;
				node.m_method_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule method-modifiers
		//

		public void _init ()
		{
			m_method_modifier = null;
			m_method_modifiers = null;
		}

		public delegate object IteratorDelegate (method_modifiers p_method_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<method_modifiers> stack = new Stack<method_modifiers> ();
			method_modifiers p_method_modifiers;
			for (p_method_modifiers = this; p_method_modifiers != null; p_method_modifiers = p_method_modifiers.m_method_modifiers)
				stack.Push (p_method_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule method-modifiers

		// counter of all nodes associated with syntax rule method-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule method-modifiers
		[DataMember (Name = "m_method_modifier")] public method_modifier m_method_modifier { get; private set; }
		[DataMember (Name = "m_method_modifiers")] public method_modifiers m_method_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule method-modifiers

		// delegate function (callback) prototype associated with syntax rule method-modifiers
		public delegate bool method_modifiers_Callback (SyntaxTreeCallbackReason reason, method_modifiers.production_kind kind, method_modifiers p_method_modifiers);

		// event associated with syntax rule method-modifiers
		public event method_modifiers_Callback method_modifiers_Event;

		// event trigger associated with syntax rule method-modifiers
		public bool Raise_method_modifiers_Event (SyntaxTreeCallbackReason reason, method_modifiers.production_kind kind, method_modifiers p_method_modifiers)
		{
			bool? status = method_modifiers_Event?.Invoke (reason, kind, p_method_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule method-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule method-modifiers
		//

		public void Traverse (method_modifiers p_method_modifiers)
		{
			if (p_method_modifiers.isLocked())
				return;
			if (Raise_method_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (method_modifiers.production_kind) p_method_modifiers.kind, p_method_modifiers))
				p_method_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					method_modifiers.production_kind kind = (method_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case method_modifiers.production_kind.g_method_modifiers_1:
								// traverse syntax tree node associated with production
								// method-modifiers: method-modifier

								if (Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_method_modifier);
								node.turn_inc ();
								Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case method_modifiers.production_kind.g_method_modifiers_2:
								// traverse syntax tree node associated with production
								// method-modifiers: method-modifiers method-modifier

								if (Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_method_modifier);
								node.turn_inc ();
								Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_method_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_method_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (method_modifiers.production_kind) p_method_modifiers.kind, p_method_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule method-modifiers
		//

		public void TraverseCommon (method_modifiers p_method_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_method_modifiers.kind, p_method_modifiers))
				p_method_modifiers.Iterate (null, (node, appData) =>
				{
					method_modifiers.production_kind kind = (method_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case method_modifiers.production_kind.g_method_modifiers_1:
							// traverse syntax tree node associated with production
							// method-modifiers: method-modifier

							TraverseCommon (node.m_method_modifier);
							break;
						case method_modifiers.production_kind.g_method_modifiers_2:
							// traverse syntax tree node associated with production
							// method-modifiers: method-modifiers method-modifier

							TraverseCommon (node.m_method_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_method_modifiers.kind, p_method_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule method-modifiers

		//
		// create syntax tree node associated with production
		// method-modifiers: method-modifier

		//

		public method_modifiers method_modifiers_1 (method_modifier p_method_modifier)
		{
			method_modifiers p_method_modifiers_ref = new method_modifiers(p_method_modifier);
			p_method_modifier.parent = p_method_modifiers_ref;
			Raise_method_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_modifiers.production_kind.g_method_modifiers_1, p_method_modifiers_ref);
			return p_method_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// method-modifiers: method-modifiers method-modifier

		//

		public method_modifiers method_modifiers_2 (method_modifiers p_method_modifiers, method_modifier p_method_modifier)
		{
			method_modifiers p_method_modifiers_ref = new method_modifiers(p_method_modifiers, p_method_modifier);
			p_method_modifiers.parent = p_method_modifiers_ref;
			p_method_modifier.parent = p_method_modifiers_ref;
			Raise_method_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_modifiers.production_kind.g_method_modifiers_2, p_method_modifiers_ref);
			return p_method_modifiers_ref;
		}
		#endregion
	};
}
