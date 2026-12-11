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
	// class associated with syntax rule enum-modifiers
	//

	[DataContract]
	public class	enum_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-modifiers
		{
			g_enum_modifiers_1 = 1,	// enum-modifier

			g_enum_modifiers_2 = 2,	// enum-modifiers enum-modifier

		};
		#endregion
		#region production markers associated with the syntax rule enum-modifiers

		// markers associated with production: enum-modifiers -> enum-modifier

		public enum production_marker_1 : ushort
		{
			m_enum_modifier,
			final
		};

		// markers associated with production: enum-modifiers -> enum-modifiers enum-modifier

		public enum production_marker_2 : ushort
		{
			m_enum_modifiers,
			m_enum_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule enum-modifiers

		//
		// Constructor associated with the following production(s)
		// enum-modifiers -> enum-modifier

		//

		public enum_modifiers (enum_modifier p_enum_modifier) : base ((uint) ProductionID._enum_modifiers_ID, (uint) production_kind.g_enum_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_enum_modifier = p_enum_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// enum-modifiers -> enum-modifiers enum-modifier

		//

		public enum_modifiers (enum_modifiers p_enum_modifiers, enum_modifier p_enum_modifier) : base ((uint) ProductionID._enum_modifiers_ID, (uint) production_kind.g_enum_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_enum_modifiers = p_enum_modifiers;
			children[1] = m_enum_modifier = p_enum_modifier;
		}

		public enum_modifiers () { }

		// Copy constructor

		public enum_modifiers (enum_modifiers p_enum_modifiers) : base (p_enum_modifiers.id, p_enum_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_modifiers.appInfo;
			switch ((production_kind) p_enum_modifiers.kind)
			{
				case production_kind.g_enum_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_enum_modifier = (p_enum_modifiers.m_enum_modifier != null) ? new enum_modifier (p_enum_modifiers.m_enum_modifier) : null) != null) m_enum_modifier.parent = this;
					break;
				case production_kind.g_enum_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_enum_modifiers = (p_enum_modifiers.m_enum_modifiers != null) ? new enum_modifiers (p_enum_modifiers.m_enum_modifiers) : null) != null) m_enum_modifiers.parent = this;
					if ((children [1] = m_enum_modifier = (p_enum_modifiers.m_enum_modifier != null) ? new enum_modifier (p_enum_modifiers.m_enum_modifier) : null) != null) m_enum_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_enum_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-modifiers

		// Content changing function(s) associated with production(s) of syntax rule enum-modifiers

		//
		// Content changing function associated with following production(s)
		// enum-modifiers -> enum-modifier

		//

		public void change(enum_modifier p_enum_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_enum_modifier = p_enum_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// enum-modifiers -> enum-modifiers enum-modifier

		//

		public void change(enum_modifiers p_enum_modifiers, enum_modifier p_enum_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_enum_modifiers = p_enum_modifiers;
			children [1] = m_enum_modifier = p_enum_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_enum_modifier != null) && node.m_enum_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-modifiers

		//
		// emit production tree node associated with any production of syntax rule enum-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_enum_modifiers_1:
						// emit syntax tree node associated with production
						// enum-modifiers: enum-modifier

						s += " " + node.m_enum_modifier.Emit (depth - 1);
						break;
					case production_kind.g_enum_modifiers_2:
						// emit syntax tree node associated with production
						// enum-modifiers: enum-modifiers enum-modifier

						s += " " + node.m_enum_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "enum_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_enum_modifiers_1:
						// emit syntax tree node associated with production
						// enum-modifiers: enum-modifier

						str += node.m_enum_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_enum_modifiers_2:
						// emit syntax tree node associated with production
						// enum-modifiers: enum-modifiers enum-modifier

						str += ' ';
						str += node.m_enum_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					enum_modifiers.production_kind kind = (enum_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case enum_modifiers.production_kind.g_enum_modifiers_1:
							// traverse syntax tree node associated with production
							// enum-modifiers: enum-modifier

							node.m_enum_modifier.Visit (visitor, appData);
							break;
						case enum_modifiers.production_kind.g_enum_modifiers_2:
							// traverse syntax tree node associated with production
							// enum-modifiers: enum-modifiers enum-modifier

							node.m_enum_modifier.Visit (visitor, appData);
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
			for (enum_modifiers node = this; node != null; node = node.m_enum_modifiers)
			{
				node.parent = parent;
				node.m_enum_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule enum-modifiers
		//

		public void _init ()
		{
			m_enum_modifier = null;
			m_enum_modifiers = null;
		}

		public delegate object IteratorDelegate (enum_modifiers p_enum_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<enum_modifiers> stack = new Stack<enum_modifiers> ();
			enum_modifiers p_enum_modifiers;
			for (p_enum_modifiers = this; p_enum_modifiers != null; p_enum_modifiers = p_enum_modifiers.m_enum_modifiers)
				stack.Push (p_enum_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-modifiers

		// counter of all nodes associated with syntax rule enum-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-modifiers
		[DataMember (Name = "m_enum_modifier")] public enum_modifier m_enum_modifier { get; private set; }
		[DataMember (Name = "m_enum_modifiers")] public enum_modifiers m_enum_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-modifiers

		// delegate function (callback) prototype associated with syntax rule enum-modifiers
		public delegate bool enum_modifiers_Callback (SyntaxTreeCallbackReason reason, enum_modifiers.production_kind kind, enum_modifiers p_enum_modifiers);

		// event associated with syntax rule enum-modifiers
		public event enum_modifiers_Callback enum_modifiers_Event;

		// event trigger associated with syntax rule enum-modifiers
		public bool Raise_enum_modifiers_Event (SyntaxTreeCallbackReason reason, enum_modifiers.production_kind kind, enum_modifiers p_enum_modifiers)
		{
			bool? status = enum_modifiers_Event?.Invoke (reason, kind, p_enum_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifiers
		//

		public void Traverse (enum_modifiers p_enum_modifiers)
		{
			if (p_enum_modifiers.isLocked())
				return;
			if (Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (enum_modifiers.production_kind) p_enum_modifiers.kind, p_enum_modifiers))
				p_enum_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					enum_modifiers.production_kind kind = (enum_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case enum_modifiers.production_kind.g_enum_modifiers_1:
								// traverse syntax tree node associated with production
								// enum-modifiers: enum-modifier

								if (Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_enum_modifier);
								node.turn_inc ();
								Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case enum_modifiers.production_kind.g_enum_modifiers_2:
								// traverse syntax tree node associated with production
								// enum-modifiers: enum-modifiers enum-modifier

								if (Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_enum_modifier);
								node.turn_inc ();
								Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (enum_modifiers.production_kind) p_enum_modifiers.kind, p_enum_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifiers
		//

		public void TraverseCommon (enum_modifiers p_enum_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_enum_modifiers.kind, p_enum_modifiers))
				p_enum_modifiers.Iterate (null, (node, appData) =>
				{
					enum_modifiers.production_kind kind = (enum_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case enum_modifiers.production_kind.g_enum_modifiers_1:
							// traverse syntax tree node associated with production
							// enum-modifiers: enum-modifier

							TraverseCommon (node.m_enum_modifier);
							break;
						case enum_modifiers.production_kind.g_enum_modifiers_2:
							// traverse syntax tree node associated with production
							// enum-modifiers: enum-modifiers enum-modifier

							TraverseCommon (node.m_enum_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_enum_modifiers.kind, p_enum_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-modifiers

		//
		// create syntax tree node associated with production
		// enum-modifiers: enum-modifier

		//

		public enum_modifiers enum_modifiers_1 (enum_modifier p_enum_modifier)
		{
			enum_modifiers p_enum_modifiers_ref = new enum_modifiers(p_enum_modifier);
			p_enum_modifier.parent = p_enum_modifiers_ref;
			Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifiers.production_kind.g_enum_modifiers_1, p_enum_modifiers_ref);
			return p_enum_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-modifiers: enum-modifiers enum-modifier

		//

		public enum_modifiers enum_modifiers_2 (enum_modifiers p_enum_modifiers, enum_modifier p_enum_modifier)
		{
			enum_modifiers p_enum_modifiers_ref = new enum_modifiers(p_enum_modifiers, p_enum_modifier);
			p_enum_modifiers.parent = p_enum_modifiers_ref;
			p_enum_modifier.parent = p_enum_modifiers_ref;
			Raise_enum_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifiers.production_kind.g_enum_modifiers_2, p_enum_modifiers_ref);
			return p_enum_modifiers_ref;
		}
		#endregion
	};
}
