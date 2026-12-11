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
	// class associated with syntax rule local-function-modifiers
	//

	[DataContract]
	public class	local_function_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-function-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-function-modifiers
		{
			g_local_function_modifiers_1 = 1,	// local-function-modifier

			g_local_function_modifiers_2 = 2,	// local-function-modifiers local-function-modifier

		};
		#endregion
		#region production markers associated with the syntax rule local-function-modifiers

		// markers associated with production: local-function-modifiers -> local-function-modifier

		public enum production_marker_1 : ushort
		{
			m_local_function_modifier,
			final
		};

		// markers associated with production: local-function-modifiers -> local-function-modifiers local-function-modifier

		public enum production_marker_2 : ushort
		{
			m_local_function_modifiers,
			m_local_function_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-function-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule local-function-modifiers

		//
		// Constructor associated with the following production(s)
		// local-function-modifiers -> local-function-modifier

		//

		public local_function_modifiers (local_function_modifier p_local_function_modifier) : base ((uint) ProductionID._local_function_modifiers_ID, (uint) production_kind.g_local_function_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_local_function_modifier = p_local_function_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// local-function-modifiers -> local-function-modifiers local-function-modifier

		//

		public local_function_modifiers (local_function_modifiers p_local_function_modifiers, local_function_modifier p_local_function_modifier) : base ((uint) ProductionID._local_function_modifiers_ID, (uint) production_kind.g_local_function_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_local_function_modifiers = p_local_function_modifiers;
			children[1] = m_local_function_modifier = p_local_function_modifier;
		}

		public local_function_modifiers () { }

		// Copy constructor

		public local_function_modifiers (local_function_modifiers p_local_function_modifiers) : base (p_local_function_modifiers.id, p_local_function_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_function_modifiers.appInfo;
			switch ((production_kind) p_local_function_modifiers.kind)
			{
				case production_kind.g_local_function_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_local_function_modifier = (p_local_function_modifiers.m_local_function_modifier != null) ? new local_function_modifier (p_local_function_modifiers.m_local_function_modifier) : null) != null) m_local_function_modifier.parent = this;
					break;
				case production_kind.g_local_function_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_local_function_modifiers = (p_local_function_modifiers.m_local_function_modifiers != null) ? new local_function_modifiers (p_local_function_modifiers.m_local_function_modifiers) : null) != null) m_local_function_modifiers.parent = this;
					if ((children [1] = m_local_function_modifier = (p_local_function_modifiers.m_local_function_modifier != null) ? new local_function_modifier (p_local_function_modifiers.m_local_function_modifier) : null) != null) m_local_function_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_function_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_function_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_local_function_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-function-modifiers

		// Content changing function(s) associated with production(s) of syntax rule local-function-modifiers

		//
		// Content changing function associated with following production(s)
		// local-function-modifiers -> local-function-modifier

		//

		public void change(local_function_modifier p_local_function_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_function_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_local_function_modifier = p_local_function_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// local-function-modifiers -> local-function-modifiers local-function-modifier

		//

		public void change(local_function_modifiers p_local_function_modifiers, local_function_modifier p_local_function_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_function_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_local_function_modifiers = p_local_function_modifiers;
			children [1] = m_local_function_modifier = p_local_function_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-function-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_local_function_modifier != null) && node.m_local_function_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-function-modifiers

		//
		// emit production tree node associated with any production of syntax rule local-function-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_local_function_modifiers_1:
						// emit syntax tree node associated with production
						// local-function-modifiers: local-function-modifier

						s += " " + node.m_local_function_modifier.Emit (depth - 1);
						break;
					case production_kind.g_local_function_modifiers_2:
						// emit syntax tree node associated with production
						// local-function-modifiers: local-function-modifiers local-function-modifier

						s += " " + node.m_local_function_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-function-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "local_function_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_local_function_modifiers_1:
						// emit syntax tree node associated with production
						// local-function-modifiers: local-function-modifier

						str += node.m_local_function_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_local_function_modifiers_2:
						// emit syntax tree node associated with production
						// local-function-modifiers: local-function-modifiers local-function-modifier

						str += ' ';
						str += node.m_local_function_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-function-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					local_function_modifiers.production_kind kind = (local_function_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case local_function_modifiers.production_kind.g_local_function_modifiers_1:
							// traverse syntax tree node associated with production
							// local-function-modifiers: local-function-modifier

							node.m_local_function_modifier.Visit (visitor, appData);
							break;
						case local_function_modifiers.production_kind.g_local_function_modifiers_2:
							// traverse syntax tree node associated with production
							// local-function-modifiers: local-function-modifiers local-function-modifier

							node.m_local_function_modifier.Visit (visitor, appData);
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
			for (local_function_modifiers node = this; node != null; node = node.m_local_function_modifiers)
			{
				node.parent = parent;
				node.m_local_function_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule local-function-modifiers
		//

		public void _init ()
		{
			m_local_function_modifier = null;
			m_local_function_modifiers = null;
		}

		public delegate object IteratorDelegate (local_function_modifiers p_local_function_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<local_function_modifiers> stack = new Stack<local_function_modifiers> ();
			local_function_modifiers p_local_function_modifiers;
			for (p_local_function_modifiers = this; p_local_function_modifiers != null; p_local_function_modifiers = p_local_function_modifiers.m_local_function_modifiers)
				stack.Push (p_local_function_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-function-modifiers

		// counter of all nodes associated with syntax rule local-function-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-function-modifiers
		[DataMember (Name = "m_local_function_modifier")] public local_function_modifier m_local_function_modifier { get; private set; }
		[DataMember (Name = "m_local_function_modifiers")] public local_function_modifiers m_local_function_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-function-modifiers

		// delegate function (callback) prototype associated with syntax rule local-function-modifiers
		public delegate bool local_function_modifiers_Callback (SyntaxTreeCallbackReason reason, local_function_modifiers.production_kind kind, local_function_modifiers p_local_function_modifiers);

		// event associated with syntax rule local-function-modifiers
		public event local_function_modifiers_Callback local_function_modifiers_Event;

		// event trigger associated with syntax rule local-function-modifiers
		public bool Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason reason, local_function_modifiers.production_kind kind, local_function_modifiers p_local_function_modifiers)
		{
			bool? status = local_function_modifiers_Event?.Invoke (reason, kind, p_local_function_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-function-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifiers
		//

		public void Traverse (local_function_modifiers p_local_function_modifiers)
		{
			if (p_local_function_modifiers.isLocked())
				return;
			if (Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (local_function_modifiers.production_kind) p_local_function_modifiers.kind, p_local_function_modifiers))
				p_local_function_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					local_function_modifiers.production_kind kind = (local_function_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case local_function_modifiers.production_kind.g_local_function_modifiers_1:
								// traverse syntax tree node associated with production
								// local-function-modifiers: local-function-modifier

								if (Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_local_function_modifier);
								node.turn_inc ();
								Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case local_function_modifiers.production_kind.g_local_function_modifiers_2:
								// traverse syntax tree node associated with production
								// local-function-modifiers: local-function-modifiers local-function-modifier

								if (Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_local_function_modifier);
								node.turn_inc ();
								Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (local_function_modifiers.production_kind) p_local_function_modifiers.kind, p_local_function_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifiers
		//

		public void TraverseCommon (local_function_modifiers p_local_function_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_local_function_modifiers.kind, p_local_function_modifiers))
				p_local_function_modifiers.Iterate (null, (node, appData) =>
				{
					local_function_modifiers.production_kind kind = (local_function_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case local_function_modifiers.production_kind.g_local_function_modifiers_1:
							// traverse syntax tree node associated with production
							// local-function-modifiers: local-function-modifier

							TraverseCommon (node.m_local_function_modifier);
							break;
						case local_function_modifiers.production_kind.g_local_function_modifiers_2:
							// traverse syntax tree node associated with production
							// local-function-modifiers: local-function-modifiers local-function-modifier

							TraverseCommon (node.m_local_function_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_local_function_modifiers.kind, p_local_function_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-function-modifiers

		//
		// create syntax tree node associated with production
		// local-function-modifiers: local-function-modifier

		//

		public local_function_modifiers local_function_modifiers_1 (local_function_modifier p_local_function_modifier)
		{
			local_function_modifiers p_local_function_modifiers_ref = new local_function_modifiers(p_local_function_modifier);
			p_local_function_modifier.parent = p_local_function_modifiers_ref;
			Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_modifiers.production_kind.g_local_function_modifiers_1, p_local_function_modifiers_ref);
			return p_local_function_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// local-function-modifiers: local-function-modifiers local-function-modifier

		//

		public local_function_modifiers local_function_modifiers_2 (local_function_modifiers p_local_function_modifiers, local_function_modifier p_local_function_modifier)
		{
			local_function_modifiers p_local_function_modifiers_ref = new local_function_modifiers(p_local_function_modifiers, p_local_function_modifier);
			p_local_function_modifiers.parent = p_local_function_modifiers_ref;
			p_local_function_modifier.parent = p_local_function_modifiers_ref;
			Raise_local_function_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_modifiers.production_kind.g_local_function_modifiers_2, p_local_function_modifiers_ref);
			return p_local_function_modifiers_ref;
		}
		#endregion
	};
}
