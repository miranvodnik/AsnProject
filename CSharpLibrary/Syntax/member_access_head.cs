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
	// class associated with syntax rule member-access-head
	//

	[DataContract]
	public class	member_access_head : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-access-head
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-access-head
		{
			g_member_access_head_1 = 1,	// primary-expression

			g_member_access_head_2 = 2,	// predefined-type

			g_member_access_head_3 = 3,	// qualified-alias-member

		};
		#endregion
		#region production markers associated with the syntax rule member-access-head

		// markers associated with production: member-access-head -> primary-expression

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			final
		};

		// markers associated with production: member-access-head -> predefined-type

		public enum production_marker_2 : ushort
		{
			m_predefined_type,
			final
		};

		// markers associated with production: member-access-head -> qualified-alias-member

		public enum production_marker_3 : ushort
		{
			m_qualified_alias_member,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-access-head

		// Constructor declaration(s) associated with production(s) of syntax rule member-access-head

		//
		// Constructor associated with the following production(s)
		// member-access-head -> primary-expression

		//

		public member_access_head (primary_expression p_primary_expression) : base ((uint) ProductionID._member_access_head_ID, (uint) production_kind.g_member_access_head_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_primary_expression = p_primary_expression;
		}

		//
		// Constructor associated with the following production(s)
		// member-access-head -> predefined-type

		//

		public member_access_head (predefined_type p_predefined_type) : base ((uint) ProductionID._member_access_head_ID, (uint) production_kind.g_member_access_head_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_predefined_type = p_predefined_type;
		}

		//
		// Constructor associated with the following production(s)
		// member-access-head -> qualified-alias-member

		//

		public member_access_head (qualified_alias_member p_qualified_alias_member) : base ((uint) ProductionID._member_access_head_ID, (uint) production_kind.g_member_access_head_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_qualified_alias_member = p_qualified_alias_member;
		}

		public member_access_head () { }

		// Copy constructor

		public member_access_head (member_access_head p_member_access_head) : base (p_member_access_head.id, p_member_access_head.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_access_head.appInfo;
			switch ((production_kind) p_member_access_head.kind)
			{
				case production_kind.g_member_access_head_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_primary_expression = (p_member_access_head.m_primary_expression != null) ? new primary_expression (p_member_access_head.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					break;
				case production_kind.g_member_access_head_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_predefined_type = (p_member_access_head.m_predefined_type != null) ? new predefined_type (p_member_access_head.m_predefined_type) : null) != null) m_predefined_type.parent = this;
					break;
				case production_kind.g_member_access_head_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_qualified_alias_member = (p_member_access_head.m_qualified_alias_member != null) ? new qualified_alias_member (p_member_access_head.m_qualified_alias_member) : null) != null) m_qualified_alias_member.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_access_head" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_access_head (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_predefined_type?.Dispose ();
			m_qualified_alias_member?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-access-head

		// Content changing function(s) associated with production(s) of syntax rule member-access-head

		//
		// Content changing function associated with following production(s)
		// member-access-head -> primary-expression

		//

		public void change(primary_expression p_primary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_access_head_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_primary_expression = p_primary_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-access-head -> predefined-type

		//

		public void change(predefined_type p_predefined_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_access_head_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_predefined_type = p_predefined_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-access-head -> qualified-alias-member

		//

		public void change(qualified_alias_member p_qualified_alias_member)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_access_head_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_qualified_alias_member = p_qualified_alias_member;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-access-head
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_predefined_type != null) && m_predefined_type.checkInclusion (element) ||
				(m_qualified_alias_member != null) && m_qualified_alias_member.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-access-head

		//
		// emit production tree node associated with any production of syntax rule member-access-head
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_member_access_head_1:
					// emit syntax tree node associated with production
					// member-access-head: primary-expression

					s += m_primary_expression.Emit (depth - 1);
				break;
				case production_kind.g_member_access_head_2:
					// emit syntax tree node associated with production
					// member-access-head: predefined-type

					s += m_predefined_type.Emit (depth - 1);
				break;
				case production_kind.g_member_access_head_3:
					// emit syntax tree node associated with production
					// member-access-head: qualified-alias-member

					s += m_qualified_alias_member.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-access-head
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "member_access_head (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_member_access_head_1:
					// emit syntax tree node associated with production
					// member-access-head: primary-expression

					s += m_primary_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_access_head_2:
					// emit syntax tree node associated with production
					// member-access-head: predefined-type

					s += m_predefined_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_access_head_3:
					// emit syntax tree node associated with production
					// member-access-head: qualified-alias-member

					s += m_qualified_alias_member.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-access-head

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-access-head with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			member_access_head.production_kind kind = (member_access_head.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case member_access_head.production_kind.g_member_access_head_1:
					// traverse syntax tree node associated with production
					// member-access-head: primary-expression

						m_primary_expression.Visit (visitor, appData);
				break;
				case member_access_head.production_kind.g_member_access_head_2:
					// traverse syntax tree node associated with production
					// member-access-head: predefined-type

						m_predefined_type.Visit (visitor, appData);
				break;
				case member_access_head.production_kind.g_member_access_head_3:
					// traverse syntax tree node associated with production
					// member-access-head: qualified-alias-member

						m_qualified_alias_member.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_predefined_type?.reparent (this);
			m_qualified_alias_member?.reparent (this);
		}

		//
		// initialize object associated with syntax rule member-access-head
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_predefined_type = null;
			m_qualified_alias_member = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-access-head

		// counter of all nodes associated with syntax rule member-access-head
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-access-head
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_predefined_type")] public predefined_type m_predefined_type { get; private set; }
		[DataMember (Name = "m_qualified_alias_member")] public qualified_alias_member m_qualified_alias_member { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-access-head

		// delegate function (callback) prototype associated with syntax rule member-access-head
		public delegate bool member_access_head_Callback (SyntaxTreeCallbackReason reason, member_access_head.production_kind kind, member_access_head p_member_access_head);

		// event associated with syntax rule member-access-head
		public event member_access_head_Callback member_access_head_Event;

		// event trigger associated with syntax rule member-access-head
		public bool Raise_member_access_head_Event (SyntaxTreeCallbackReason reason, member_access_head.production_kind kind, member_access_head p_member_access_head)
		{
			bool? status = member_access_head_Event?.Invoke (reason, kind, p_member_access_head);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-access-head
		//
		// traverse syntax tree node associated with any production of syntax rule member-access-head
		//

		public void Traverse (member_access_head p_member_access_head)
		{
			if (p_member_access_head.isLocked())
				return;
			p_member_access_head.dolock();
			member_access_head.production_kind kind = (member_access_head.production_kind) p_member_access_head.kind;
			p_member_access_head.turn_reset ();
			if (Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_member_access_head))
			switch (kind)
			{
				case member_access_head.production_kind.g_member_access_head_1:
					// traverse syntax tree node associated with production
					// member-access-head: primary-expression

					if (Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head))
						Traverse (p_member_access_head.m_primary_expression);
					p_member_access_head.turn_inc ();
					Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head);
				break;
				case member_access_head.production_kind.g_member_access_head_2:
					// traverse syntax tree node associated with production
					// member-access-head: predefined-type

					if (Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head))
						Traverse (p_member_access_head.m_predefined_type);
					p_member_access_head.turn_inc ();
					Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head);
				break;
				case member_access_head.production_kind.g_member_access_head_3:
					// traverse syntax tree node associated with production
					// member-access-head: qualified-alias-member

					if (Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head))
						Traverse (p_member_access_head.m_qualified_alias_member);
					p_member_access_head.turn_inc ();
					Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access_head);
				break;
			}
			Raise_member_access_head_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_member_access_head);
			p_member_access_head.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-access-head
		//

		public void TraverseCommon (member_access_head p_member_access_head)
		{
			member_access_head.production_kind kind = (member_access_head.production_kind) p_member_access_head.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_member_access_head))
			switch (kind)
			{
				case member_access_head.production_kind.g_member_access_head_1:
					// traverse syntax tree node associated with production
					// member-access-head: primary-expression

						TraverseCommon (p_member_access_head.m_primary_expression);
				break;
				case member_access_head.production_kind.g_member_access_head_2:
					// traverse syntax tree node associated with production
					// member-access-head: predefined-type

						TraverseCommon (p_member_access_head.m_predefined_type);
				break;
				case member_access_head.production_kind.g_member_access_head_3:
					// traverse syntax tree node associated with production
					// member-access-head: qualified-alias-member

						TraverseCommon (p_member_access_head.m_qualified_alias_member);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_member_access_head);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-access-head

		//
		// create syntax tree node associated with production
		// member-access-head: primary-expression

		//

		public member_access_head member_access_head_1 (primary_expression p_primary_expression)
		{
			member_access_head p_member_access_head_ref = new member_access_head(p_primary_expression);
			p_primary_expression.parent = p_member_access_head_ref;
			Raise_member_access_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_access_head.production_kind.g_member_access_head_1, p_member_access_head_ref);
			return p_member_access_head_ref;
		}

		//
		// create syntax tree node associated with production
		// member-access-head: predefined-type

		//

		public member_access_head member_access_head_2 (predefined_type p_predefined_type)
		{
			member_access_head p_member_access_head_ref = new member_access_head(p_predefined_type);
			p_predefined_type.parent = p_member_access_head_ref;
			Raise_member_access_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_access_head.production_kind.g_member_access_head_2, p_member_access_head_ref);
			return p_member_access_head_ref;
		}

		//
		// create syntax tree node associated with production
		// member-access-head: qualified-alias-member

		//

		public member_access_head member_access_head_3 (qualified_alias_member p_qualified_alias_member)
		{
			member_access_head p_member_access_head_ref = new member_access_head(p_qualified_alias_member);
			p_qualified_alias_member.parent = p_member_access_head_ref;
			Raise_member_access_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_access_head.production_kind.g_member_access_head_3, p_member_access_head_ref);
			return p_member_access_head_ref;
		}
		#endregion
	};
}
