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
	// class associated with syntax rule struct-modifiers
	//

	[DataContract]
	public class	struct_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-modifiers
		{
			g_struct_modifiers_1 = 1,	// struct-modifier

			g_struct_modifiers_2 = 2,	// struct-modifiers struct-modifier

		};
		#endregion
		#region production markers associated with the syntax rule struct-modifiers

		// markers associated with production: struct-modifiers -> struct-modifier

		public enum production_marker_1 : ushort
		{
			m_struct_modifier,
			final
		};

		// markers associated with production: struct-modifiers -> struct-modifiers struct-modifier

		public enum production_marker_2 : ushort
		{
			m_struct_modifiers,
			m_struct_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule struct-modifiers

		//
		// Constructor associated with the following production(s)
		// struct-modifiers -> struct-modifier

		//

		public struct_modifiers (struct_modifier p_struct_modifier) : base ((uint) ProductionID._struct_modifiers_ID, (uint) production_kind.g_struct_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_struct_modifier = p_struct_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// struct-modifiers -> struct-modifiers struct-modifier

		//

		public struct_modifiers (struct_modifiers p_struct_modifiers, struct_modifier p_struct_modifier) : base ((uint) ProductionID._struct_modifiers_ID, (uint) production_kind.g_struct_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_struct_modifiers = p_struct_modifiers;
			children[1] = m_struct_modifier = p_struct_modifier;
		}

		public struct_modifiers () { }

		// Copy constructor

		public struct_modifiers (struct_modifiers p_struct_modifiers) : base (p_struct_modifiers.id, p_struct_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_modifiers.appInfo;
			switch ((production_kind) p_struct_modifiers.kind)
			{
				case production_kind.g_struct_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct_modifier = (p_struct_modifiers.m_struct_modifier != null) ? new struct_modifier (p_struct_modifiers.m_struct_modifier) : null) != null) m_struct_modifier.parent = this;
					break;
				case production_kind.g_struct_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_struct_modifiers = (p_struct_modifiers.m_struct_modifiers != null) ? new struct_modifiers (p_struct_modifiers.m_struct_modifiers) : null) != null) m_struct_modifiers.parent = this;
					if ((children [1] = m_struct_modifier = (p_struct_modifiers.m_struct_modifier != null) ? new struct_modifier (p_struct_modifiers.m_struct_modifier) : null) != null) m_struct_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_struct_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-modifiers

		// Content changing function(s) associated with production(s) of syntax rule struct-modifiers

		//
		// Content changing function associated with following production(s)
		// struct-modifiers -> struct-modifier

		//

		public void change(struct_modifier p_struct_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_struct_modifier = p_struct_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-modifiers -> struct-modifiers struct-modifier

		//

		public void change(struct_modifiers p_struct_modifiers, struct_modifier p_struct_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_struct_modifiers = p_struct_modifiers;
			children [1] = m_struct_modifier = p_struct_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_struct_modifier != null) && node.m_struct_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-modifiers

		//
		// emit production tree node associated with any production of syntax rule struct-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_struct_modifiers_1:
						// emit syntax tree node associated with production
						// struct-modifiers: struct-modifier

						s += " " + node.m_struct_modifier.Emit (depth - 1);
						break;
					case production_kind.g_struct_modifiers_2:
						// emit syntax tree node associated with production
						// struct-modifiers: struct-modifiers struct-modifier

						s += " " + node.m_struct_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "struct_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_struct_modifiers_1:
						// emit syntax tree node associated with production
						// struct-modifiers: struct-modifier

						str += node.m_struct_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_struct_modifiers_2:
						// emit syntax tree node associated with production
						// struct-modifiers: struct-modifiers struct-modifier

						str += ' ';
						str += node.m_struct_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					struct_modifiers.production_kind kind = (struct_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case struct_modifiers.production_kind.g_struct_modifiers_1:
							// traverse syntax tree node associated with production
							// struct-modifiers: struct-modifier

							node.m_struct_modifier.Visit (visitor, appData);
							break;
						case struct_modifiers.production_kind.g_struct_modifiers_2:
							// traverse syntax tree node associated with production
							// struct-modifiers: struct-modifiers struct-modifier

							node.m_struct_modifier.Visit (visitor, appData);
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
			for (struct_modifiers node = this; node != null; node = node.m_struct_modifiers)
			{
				node.parent = parent;
				node.m_struct_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule struct-modifiers
		//

		public void _init ()
		{
			m_struct_modifier = null;
			m_struct_modifiers = null;
		}

		public delegate object IteratorDelegate (struct_modifiers p_struct_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<struct_modifiers> stack = new Stack<struct_modifiers> ();
			struct_modifiers p_struct_modifiers;
			for (p_struct_modifiers = this; p_struct_modifiers != null; p_struct_modifiers = p_struct_modifiers.m_struct_modifiers)
				stack.Push (p_struct_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-modifiers

		// counter of all nodes associated with syntax rule struct-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-modifiers
		[DataMember (Name = "m_struct_modifier")] public struct_modifier m_struct_modifier { get; private set; }
		[DataMember (Name = "m_struct_modifiers")] public struct_modifiers m_struct_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-modifiers

		// delegate function (callback) prototype associated with syntax rule struct-modifiers
		public delegate bool struct_modifiers_Callback (SyntaxTreeCallbackReason reason, struct_modifiers.production_kind kind, struct_modifiers p_struct_modifiers);

		// event associated with syntax rule struct-modifiers
		public event struct_modifiers_Callback struct_modifiers_Event;

		// event trigger associated with syntax rule struct-modifiers
		public bool Raise_struct_modifiers_Event (SyntaxTreeCallbackReason reason, struct_modifiers.production_kind kind, struct_modifiers p_struct_modifiers)
		{
			bool? status = struct_modifiers_Event?.Invoke (reason, kind, p_struct_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifiers
		//

		public void Traverse (struct_modifiers p_struct_modifiers)
		{
			if (p_struct_modifiers.isLocked())
				return;
			if (Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (struct_modifiers.production_kind) p_struct_modifiers.kind, p_struct_modifiers))
				p_struct_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					struct_modifiers.production_kind kind = (struct_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case struct_modifiers.production_kind.g_struct_modifiers_1:
								// traverse syntax tree node associated with production
								// struct-modifiers: struct-modifier

								if (Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_struct_modifier);
								node.turn_inc ();
								Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case struct_modifiers.production_kind.g_struct_modifiers_2:
								// traverse syntax tree node associated with production
								// struct-modifiers: struct-modifiers struct-modifier

								if (Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_struct_modifier);
								node.turn_inc ();
								Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (struct_modifiers.production_kind) p_struct_modifiers.kind, p_struct_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifiers
		//

		public void TraverseCommon (struct_modifiers p_struct_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_struct_modifiers.kind, p_struct_modifiers))
				p_struct_modifiers.Iterate (null, (node, appData) =>
				{
					struct_modifiers.production_kind kind = (struct_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case struct_modifiers.production_kind.g_struct_modifiers_1:
							// traverse syntax tree node associated with production
							// struct-modifiers: struct-modifier

							TraverseCommon (node.m_struct_modifier);
							break;
						case struct_modifiers.production_kind.g_struct_modifiers_2:
							// traverse syntax tree node associated with production
							// struct-modifiers: struct-modifiers struct-modifier

							TraverseCommon (node.m_struct_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_struct_modifiers.kind, p_struct_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-modifiers

		//
		// create syntax tree node associated with production
		// struct-modifiers: struct-modifier

		//

		public struct_modifiers struct_modifiers_1 (struct_modifier p_struct_modifier)
		{
			struct_modifiers p_struct_modifiers_ref = new struct_modifiers(p_struct_modifier);
			p_struct_modifier.parent = p_struct_modifiers_ref;
			Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifiers.production_kind.g_struct_modifiers_1, p_struct_modifiers_ref);
			return p_struct_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifiers: struct-modifiers struct-modifier

		//

		public struct_modifiers struct_modifiers_2 (struct_modifiers p_struct_modifiers, struct_modifier p_struct_modifier)
		{
			struct_modifiers p_struct_modifiers_ref = new struct_modifiers(p_struct_modifiers, p_struct_modifier);
			p_struct_modifiers.parent = p_struct_modifiers_ref;
			p_struct_modifier.parent = p_struct_modifiers_ref;
			Raise_struct_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifiers.production_kind.g_struct_modifiers_2, p_struct_modifiers_ref);
			return p_struct_modifiers_ref;
		}
		#endregion
	};
}
