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
	// class associated with syntax rule named-entity-part-list
	//

	[DataContract]
	public class	named_entity_part_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule named-entity-part-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule named-entity-part-list
		{
			g_named_entity_part_list_1 = 1,	// '.' simple-name-set

		};
		#endregion
		#region production markers associated with the syntax rule named-entity-part-list

		// markers associated with production: named-entity-part-list -> '.' simple-name-set

		public enum production_marker_1 : ushort
		{
			m_simple_name_set,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule named-entity-part-list

		// Constructor declaration(s) associated with production(s) of syntax rule named-entity-part-list

		//
		// Constructor associated with the following production(s)
		// named-entity-part-list -> '.' simple-name-set

		//

		public named_entity_part_list (SyntaxTreeToken p_token, simple_name_set p_simple_name_set) : base ((uint) ProductionID._named_entity_part_list_ID, (uint) production_kind.g_named_entity_part_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_dot = p_token;
			children[1] = m_simple_name_set = p_simple_name_set;
		}

		public named_entity_part_list () { }

		// Copy constructor

		public named_entity_part_list (named_entity_part_list p_named_entity_part_list) : base (p_named_entity_part_list.id, p_named_entity_part_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_named_entity_part_list.appInfo;
			switch ((production_kind) p_named_entity_part_list.kind)
			{
				case production_kind.g_named_entity_part_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_dot = (p_named_entity_part_list.m_dot != null) ? new SyntaxTreeToken (p_named_entity_part_list.m_dot) : null) != null) m_dot.parent = this;
					if ((children [1] = m_simple_name_set = (p_named_entity_part_list.m_simple_name_set != null) ? new simple_name_set (p_named_entity_part_list.m_simple_name_set) : null) != null) m_simple_name_set.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "named_entity_part_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new named_entity_part_list (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_dot?.Dispose ();
			m_simple_name_set?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule named-entity-part-list

		// Content changing function(s) associated with production(s) of syntax rule named-entity-part-list

		//
		// Content changing function associated with following production(s)
		// named-entity-part-list -> '.' simple-name-set

		//

		public void change(SyntaxTreeToken p_token, simple_name_set p_simple_name_set)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_entity_part_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_dot = p_token;
			children [1] = m_simple_name_set = p_simple_name_set;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule named-entity-part-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name_set != null) && m_simple_name_set.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule named-entity-part-list

		//
		// emit production tree node associated with any production of syntax rule named-entity-part-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_named_entity_part_list_1:
					// emit syntax tree node associated with production
					// named-entity-part-list: '.' simple-name-set

					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name_set.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule named-entity-part-list
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "named_entity_part_list (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_named_entity_part_list_1:
					// emit syntax tree node associated with production
					// named-entity-part-list: '.' simple-name-set

					s += "dot";
					s += ' ';
					s += m_simple_name_set.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule named-entity-part-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-part-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			named_entity_part_list.production_kind kind = (named_entity_part_list.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case named_entity_part_list.production_kind.g_named_entity_part_list_1:
					// traverse syntax tree node associated with production
					// named-entity-part-list: '.' simple-name-set

						m_dot.Visit (visitor, appData);
						m_simple_name_set.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_dot?.reparent (this);
			m_simple_name_set?.reparent (this);
		}

		//
		// initialize object associated with syntax rule named-entity-part-list
		//

		public void _init ()
		{
			m_dot = null;
			m_simple_name_set = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule named-entity-part-list

		// counter of all nodes associated with syntax rule named-entity-part-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule named-entity-part-list
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name_set")] public simple_name_set m_simple_name_set { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule named-entity-part-list

		// delegate function (callback) prototype associated with syntax rule named-entity-part-list
		public delegate bool named_entity_part_list_Callback (SyntaxTreeCallbackReason reason, named_entity_part_list.production_kind kind, named_entity_part_list p_named_entity_part_list);

		// event associated with syntax rule named-entity-part-list
		public event named_entity_part_list_Callback named_entity_part_list_Event;

		// event trigger associated with syntax rule named-entity-part-list
		public bool Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason reason, named_entity_part_list.production_kind kind, named_entity_part_list p_named_entity_part_list)
		{
			bool? status = named_entity_part_list_Event?.Invoke (reason, kind, p_named_entity_part_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule named-entity-part-list
		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-part-list
		//

		public void Traverse (named_entity_part_list p_named_entity_part_list)
		{
			if (p_named_entity_part_list.isLocked())
				return;
			p_named_entity_part_list.dolock();
			named_entity_part_list.production_kind kind = (named_entity_part_list.production_kind) p_named_entity_part_list.kind;
			p_named_entity_part_list.turn_reset ();
			if (Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_named_entity_part_list))
			switch (kind)
			{
				case named_entity_part_list.production_kind.g_named_entity_part_list_1:
					// traverse syntax tree node associated with production
					// named-entity-part-list: '.' simple-name-set

					if (Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_part_list))
						Traverse (p_named_entity_part_list.m_simple_name_set);
					p_named_entity_part_list.turn_inc ();
					Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_part_list);
				break;
			}
			Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_named_entity_part_list);
			p_named_entity_part_list.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-part-list
		//

		public void TraverseCommon (named_entity_part_list p_named_entity_part_list)
		{
			named_entity_part_list.production_kind kind = (named_entity_part_list.production_kind) p_named_entity_part_list.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_named_entity_part_list))
			switch (kind)
			{
				case named_entity_part_list.production_kind.g_named_entity_part_list_1:
					// traverse syntax tree node associated with production
					// named-entity-part-list: '.' simple-name-set

						TraverseCommon (p_named_entity_part_list.m_dot);
						TraverseCommon (p_named_entity_part_list.m_simple_name_set);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_named_entity_part_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule named-entity-part-list

		//
		// create syntax tree node associated with production
		// named-entity-part-list: '.' simple-name-set

		//

		public named_entity_part_list named_entity_part_list_1 (SyntaxTreeToken p_token, simple_name_set p_simple_name_set)
		{
			named_entity_part_list p_named_entity_part_list_ref = new named_entity_part_list(p_token, p_simple_name_set);
			p_token.parent = p_named_entity_part_list_ref;
			p_simple_name_set.parent = p_named_entity_part_list_ref;
			Raise_named_entity_part_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_part_list.production_kind.g_named_entity_part_list_1, p_named_entity_part_list_ref);
			return p_named_entity_part_list_ref;
		}
		#endregion
	};
}
