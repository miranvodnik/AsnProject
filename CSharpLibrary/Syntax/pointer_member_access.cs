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
	// class associated with syntax rule pointer-member-access
	//

	[DataContract]
	public class	pointer_member_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule pointer-member-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule pointer-member-access
		{
			g_pointer_member_access_1 = 1,	// primary-expression '->' simple-name

		};
		#endregion
		#region production markers associated with the syntax rule pointer-member-access

		// markers associated with production: pointer-member-access -> primary-expression '->' simple-name

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			m_simple_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule pointer-member-access

		// Constructor declaration(s) associated with production(s) of syntax rule pointer-member-access

		//
		// Constructor associated with the following production(s)
		// pointer-member-access -> primary-expression '->' simple-name

		//

		public pointer_member_access (primary_expression p_primary_expression, SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._pointer_member_access_ID, (uint) production_kind.g_pointer_member_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_primary_expression = p_primary_expression;
			children[1] = m_ptr_op = p_token;
			children[2] = m_simple_name = p_simple_name;
		}

		public pointer_member_access () { }

		// Copy constructor

		public pointer_member_access (pointer_member_access p_pointer_member_access) : base (p_pointer_member_access.id, p_pointer_member_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_pointer_member_access.appInfo;
			switch ((production_kind) p_pointer_member_access.kind)
			{
				case production_kind.g_pointer_member_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_primary_expression = (p_pointer_member_access.m_primary_expression != null) ? new primary_expression (p_pointer_member_access.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					if ((children [1] = m_ptr_op = (p_pointer_member_access.m_ptr_op != null) ? new SyntaxTreeToken (p_pointer_member_access.m_ptr_op) : null) != null) m_ptr_op.parent = this;
					if ((children [2] = m_simple_name = (p_pointer_member_access.m_simple_name != null) ? new simple_name (p_pointer_member_access.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "pointer_member_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new pointer_member_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_ptr_op?.Dispose ();
			m_simple_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule pointer-member-access

		// Content changing function(s) associated with production(s) of syntax rule pointer-member-access

		//
		// Content changing function associated with following production(s)
		// pointer-member-access -> primary-expression '->' simple-name

		//

		public void change(primary_expression p_primary_expression, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_pointer_member_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_primary_expression = p_primary_expression;
			children [1] = m_ptr_op = p_token;
			children [2] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule pointer-member-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_ptr_op != null) && m_ptr_op.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule pointer-member-access

		//
		// emit production tree node associated with any production of syntax rule pointer-member-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_pointer_member_access_1:
					// emit syntax tree node associated with production
					// pointer-member-access: primary-expression '->' simple-name

					s += m_primary_expression.Emit (depth - 1);
					s += " ";
					s += m_ptr_op.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule pointer-member-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "pointer_member_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_pointer_member_access_1:
					// emit syntax tree node associated with production
					// pointer-member-access: primary-expression '->' simple-name

					s += m_primary_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "ptr_op";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule pointer-member-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-member-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			pointer_member_access.production_kind kind = (pointer_member_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case pointer_member_access.production_kind.g_pointer_member_access_1:
					// traverse syntax tree node associated with production
					// pointer-member-access: primary-expression '->' simple-name

						m_primary_expression.Visit (visitor, appData);
						m_ptr_op.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_ptr_op?.reparent (this);
			m_simple_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule pointer-member-access
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_ptr_op = null;
			m_simple_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule pointer-member-access

		// counter of all nodes associated with syntax rule pointer-member-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule pointer-member-access
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_ptr_op")] public SyntaxTreeToken m_ptr_op { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule pointer-member-access

		// delegate function (callback) prototype associated with syntax rule pointer-member-access
		public delegate bool pointer_member_access_Callback (SyntaxTreeCallbackReason reason, pointer_member_access.production_kind kind, pointer_member_access p_pointer_member_access);

		// event associated with syntax rule pointer-member-access
		public event pointer_member_access_Callback pointer_member_access_Event;

		// event trigger associated with syntax rule pointer-member-access
		public bool Raise_pointer_member_access_Event (SyntaxTreeCallbackReason reason, pointer_member_access.production_kind kind, pointer_member_access p_pointer_member_access)
		{
			bool? status = pointer_member_access_Event?.Invoke (reason, kind, p_pointer_member_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule pointer-member-access
		//
		// traverse syntax tree node associated with any production of syntax rule pointer-member-access
		//

		public void Traverse (pointer_member_access p_pointer_member_access)
		{
			if (p_pointer_member_access.isLocked())
				return;
			p_pointer_member_access.dolock();
			pointer_member_access.production_kind kind = (pointer_member_access.production_kind) p_pointer_member_access.kind;
			p_pointer_member_access.turn_reset ();
			if (Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_pointer_member_access))
			switch (kind)
			{
				case pointer_member_access.production_kind.g_pointer_member_access_1:
					// traverse syntax tree node associated with production
					// pointer-member-access: primary-expression '->' simple-name

					if (Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_member_access))
						Traverse (p_pointer_member_access.m_primary_expression);
					p_pointer_member_access.turn_inc ();
					if (Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_member_access))
						Traverse (p_pointer_member_access.m_simple_name);
					p_pointer_member_access.turn_inc ();
					Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_member_access);
				break;
			}
			Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_pointer_member_access);
			p_pointer_member_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-member-access
		//

		public void TraverseCommon (pointer_member_access p_pointer_member_access)
		{
			pointer_member_access.production_kind kind = (pointer_member_access.production_kind) p_pointer_member_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_pointer_member_access))
			switch (kind)
			{
				case pointer_member_access.production_kind.g_pointer_member_access_1:
					// traverse syntax tree node associated with production
					// pointer-member-access: primary-expression '->' simple-name

						TraverseCommon (p_pointer_member_access.m_primary_expression);
						TraverseCommon (p_pointer_member_access.m_ptr_op);
						TraverseCommon (p_pointer_member_access.m_simple_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_pointer_member_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule pointer-member-access

		//
		// create syntax tree node associated with production
		// pointer-member-access: primary-expression '->' simple-name

		//

		public pointer_member_access pointer_member_access_1 (primary_expression p_primary_expression, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			pointer_member_access p_pointer_member_access_ref = new pointer_member_access(p_primary_expression, p_token, p_simple_name);
			p_primary_expression.parent = p_pointer_member_access_ref;
			p_token.parent = p_pointer_member_access_ref;
			p_simple_name.parent = p_pointer_member_access_ref;
			Raise_pointer_member_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pointer_member_access.production_kind.g_pointer_member_access_1, p_pointer_member_access_ref);
			return p_pointer_member_access_ref;
		}
		#endregion
	};
}
