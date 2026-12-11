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
	// class associated with syntax rule member-access
	//

	[DataContract]
	public class	member_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-access
		{
			g_member_access_1 = 1,	// member-access-head aif-op-sign-optional '.' simple-name

		};
		#endregion
		#region production markers associated with the syntax rule member-access

		// markers associated with production: member-access -> member-access-head aif-op-sign-optional '.' simple-name

		public enum production_marker_1 : ushort
		{
			m_member_access_head,
			m_aif_op_sign_optional,
			m_simple_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-access

		// Constructor declaration(s) associated with production(s) of syntax rule member-access

		//
		// Constructor associated with the following production(s)
		// member-access -> member-access-head aif-op-sign-optional '.' simple-name

		//

		public member_access (member_access_head p_member_access_head, aif_op_sign_optional p_aif_op_sign_optional, SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._member_access_ID, (uint) production_kind.g_member_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_member_access_head = p_member_access_head;
			children[1] = m_aif_op_sign_optional = p_aif_op_sign_optional;
			children[2] = m_dot = p_token;
			children[3] = m_simple_name = p_simple_name;
		}

		public member_access () { }

		// Copy constructor

		public member_access (member_access p_member_access) : base (p_member_access.id, p_member_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_access.appInfo;
			switch ((production_kind) p_member_access.kind)
			{
				case production_kind.g_member_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_member_access_head = (p_member_access.m_member_access_head != null) ? new member_access_head (p_member_access.m_member_access_head) : null) != null) m_member_access_head.parent = this;
					if ((children [1] = m_aif_op_sign_optional = (p_member_access.m_aif_op_sign_optional != null) ? new aif_op_sign_optional (p_member_access.m_aif_op_sign_optional) : null) != null) m_aif_op_sign_optional.parent = this;
					if ((children [2] = m_dot = (p_member_access.m_dot != null) ? new SyntaxTreeToken (p_member_access.m_dot) : null) != null) m_dot.parent = this;
					if ((children [3] = m_simple_name = (p_member_access.m_simple_name != null) ? new simple_name (p_member_access.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_member_access_head?.Dispose ();
			m_aif_op_sign_optional?.Dispose ();
			m_dot?.Dispose ();
			m_simple_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-access

		// Content changing function(s) associated with production(s) of syntax rule member-access

		//
		// Content changing function associated with following production(s)
		// member-access -> member-access-head aif-op-sign-optional '.' simple-name

		//

		public void change(member_access_head p_member_access_head, aif_op_sign_optional p_aif_op_sign_optional, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_member_access_head = p_member_access_head;
			children [1] = m_aif_op_sign_optional = p_aif_op_sign_optional;
			children [2] = m_dot = p_token;
			children [3] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_member_access_head != null) && m_member_access_head.checkInclusion (element) ||
				(m_aif_op_sign_optional != null) && m_aif_op_sign_optional.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-access

		//
		// emit production tree node associated with any production of syntax rule member-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_member_access_1:
					// emit syntax tree node associated with production
					// member-access: member-access-head aif-op-sign-optional '.' simple-name

					s += m_member_access_head.Emit (depth - 1);
					s += " ";
					s += m_aif_op_sign_optional.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "member_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_member_access_1:
					// emit syntax tree node associated with production
					// member-access: member-access-head aif-op-sign-optional '.' simple-name

					s += m_member_access_head.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_aif_op_sign_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "dot";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			member_access.production_kind kind = (member_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case member_access.production_kind.g_member_access_1:
					// traverse syntax tree node associated with production
					// member-access: member-access-head aif-op-sign-optional '.' simple-name

						m_member_access_head.Visit (visitor, appData);
						m_aif_op_sign_optional.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_member_access_head?.reparent (this);
			m_aif_op_sign_optional?.reparent (this);
			m_dot?.reparent (this);
			m_simple_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule member-access
		//

		public void _init ()
		{
			m_member_access_head = null;
			m_aif_op_sign_optional = null;
			m_dot = null;
			m_simple_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-access

		// counter of all nodes associated with syntax rule member-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-access
		[DataMember (Name = "m_member_access_head")] public member_access_head m_member_access_head { get; private set; }
		[DataMember (Name = "m_aif_op_sign_optional")] public aif_op_sign_optional m_aif_op_sign_optional { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-access

		// delegate function (callback) prototype associated with syntax rule member-access
		public delegate bool member_access_Callback (SyntaxTreeCallbackReason reason, member_access.production_kind kind, member_access p_member_access);

		// event associated with syntax rule member-access
		public event member_access_Callback member_access_Event;

		// event trigger associated with syntax rule member-access
		public bool Raise_member_access_Event (SyntaxTreeCallbackReason reason, member_access.production_kind kind, member_access p_member_access)
		{
			bool? status = member_access_Event?.Invoke (reason, kind, p_member_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-access
		//
		// traverse syntax tree node associated with any production of syntax rule member-access
		//

		public void Traverse (member_access p_member_access)
		{
			if (p_member_access.isLocked())
				return;
			p_member_access.dolock();
			member_access.production_kind kind = (member_access.production_kind) p_member_access.kind;
			p_member_access.turn_reset ();
			if (Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_member_access))
			switch (kind)
			{
				case member_access.production_kind.g_member_access_1:
					// traverse syntax tree node associated with production
					// member-access: member-access-head aif-op-sign-optional '.' simple-name

					if (Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access))
						Traverse (p_member_access.m_member_access_head);
					p_member_access.turn_inc ();
					if (Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access))
						Traverse (p_member_access.m_aif_op_sign_optional);
					p_member_access.turn_inc ();
					if (Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access))
						Traverse (p_member_access.m_simple_name);
					p_member_access.turn_inc ();
					Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_access);
				break;
			}
			Raise_member_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_member_access);
			p_member_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-access
		//

		public void TraverseCommon (member_access p_member_access)
		{
			member_access.production_kind kind = (member_access.production_kind) p_member_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_member_access))
			switch (kind)
			{
				case member_access.production_kind.g_member_access_1:
					// traverse syntax tree node associated with production
					// member-access: member-access-head aif-op-sign-optional '.' simple-name

						TraverseCommon (p_member_access.m_member_access_head);
						TraverseCommon (p_member_access.m_aif_op_sign_optional);
						TraverseCommon (p_member_access.m_dot);
						TraverseCommon (p_member_access.m_simple_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_member_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-access

		//
		// create syntax tree node associated with production
		// member-access: member-access-head aif-op-sign-optional '.' simple-name

		//

		public member_access member_access_1 (member_access_head p_member_access_head, aif_op_sign_optional p_aif_op_sign_optional, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			member_access p_member_access_ref = new member_access(p_member_access_head, p_aif_op_sign_optional, p_token, p_simple_name);
			p_member_access_head.parent = p_member_access_ref;
			p_aif_op_sign_optional.parent = p_member_access_ref;
			p_token.parent = p_member_access_ref;
			p_simple_name.parent = p_member_access_ref;
			Raise_member_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_access.production_kind.g_member_access_1, p_member_access_ref);
			return p_member_access_ref;
		}
		#endregion
	};
}
