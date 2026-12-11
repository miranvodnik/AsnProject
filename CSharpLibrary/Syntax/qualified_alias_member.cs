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
	// class associated with syntax rule qualified-alias-member
	//

	[DataContract]
	public class	qualified_alias_member : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule qualified-alias-member
		public enum production_kind : ushort	// enumerated production(s) of syntax rule qualified-alias-member
		{
			g_qualified_alias_member_1 = 1,	// identifier '::' simple-name

		};
		#endregion
		#region production markers associated with the syntax rule qualified-alias-member

		// markers associated with production: qualified-alias-member -> identifier '::' simple-name

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_simple_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule qualified-alias-member

		// Constructor declaration(s) associated with production(s) of syntax rule qualified-alias-member

		//
		// Constructor associated with the following production(s)
		// qualified-alias-member -> identifier '::' simple-name

		//

		public qualified_alias_member (identifier p_identifier, SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._qualified_alias_member_ID, (uint) production_kind.g_qualified_alias_member_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_member_op = p_token;
			children[2] = m_simple_name = p_simple_name;
		}

		public qualified_alias_member () { }

		// Copy constructor

		public qualified_alias_member (qualified_alias_member p_qualified_alias_member) : base (p_qualified_alias_member.id, p_qualified_alias_member.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_qualified_alias_member.appInfo;
			switch ((production_kind) p_qualified_alias_member.kind)
			{
				case production_kind.g_qualified_alias_member_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_qualified_alias_member.m_identifier != null) ? new identifier (p_qualified_alias_member.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_member_op = (p_qualified_alias_member.m_member_op != null) ? new SyntaxTreeToken (p_qualified_alias_member.m_member_op) : null) != null) m_member_op.parent = this;
					if ((children [2] = m_simple_name = (p_qualified_alias_member.m_simple_name != null) ? new simple_name (p_qualified_alias_member.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "qualified_alias_member" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new qualified_alias_member (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_member_op?.Dispose ();
			m_simple_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule qualified-alias-member

		// Content changing function(s) associated with production(s) of syntax rule qualified-alias-member

		//
		// Content changing function associated with following production(s)
		// qualified-alias-member -> identifier '::' simple-name

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_qualified_alias_member_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_member_op = p_token;
			children [2] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule qualified-alias-member
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_member_op != null) && m_member_op.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule qualified-alias-member

		//
		// emit production tree node associated with any production of syntax rule qualified-alias-member
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_qualified_alias_member_1:
					// emit syntax tree node associated with production
					// qualified-alias-member: identifier '::' simple-name

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_member_op.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule qualified-alias-member
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "qualified_alias_member (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_qualified_alias_member_1:
					// emit syntax tree node associated with production
					// qualified-alias-member: identifier '::' simple-name

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "member_op";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule qualified-alias-member

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule qualified-alias-member with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			qualified_alias_member.production_kind kind = (qualified_alias_member.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case qualified_alias_member.production_kind.g_qualified_alias_member_1:
					// traverse syntax tree node associated with production
					// qualified-alias-member: identifier '::' simple-name

						m_identifier.Visit (visitor, appData);
						m_member_op.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_member_op?.reparent (this);
			m_simple_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule qualified-alias-member
		//

		public void _init ()
		{
			m_identifier = null;
			m_member_op = null;
			m_simple_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule qualified-alias-member

		// counter of all nodes associated with syntax rule qualified-alias-member
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule qualified-alias-member
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_member_op")] public SyntaxTreeToken m_member_op { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule qualified-alias-member

		// delegate function (callback) prototype associated with syntax rule qualified-alias-member
		public delegate bool qualified_alias_member_Callback (SyntaxTreeCallbackReason reason, qualified_alias_member.production_kind kind, qualified_alias_member p_qualified_alias_member);

		// event associated with syntax rule qualified-alias-member
		public event qualified_alias_member_Callback qualified_alias_member_Event;

		// event trigger associated with syntax rule qualified-alias-member
		public bool Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason reason, qualified_alias_member.production_kind kind, qualified_alias_member p_qualified_alias_member)
		{
			bool? status = qualified_alias_member_Event?.Invoke (reason, kind, p_qualified_alias_member);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule qualified-alias-member
		//
		// traverse syntax tree node associated with any production of syntax rule qualified-alias-member
		//

		public void Traverse (qualified_alias_member p_qualified_alias_member)
		{
			if (p_qualified_alias_member.isLocked())
				return;
			p_qualified_alias_member.dolock();
			qualified_alias_member.production_kind kind = (qualified_alias_member.production_kind) p_qualified_alias_member.kind;
			p_qualified_alias_member.turn_reset ();
			if (Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_qualified_alias_member))
			switch (kind)
			{
				case qualified_alias_member.production_kind.g_qualified_alias_member_1:
					// traverse syntax tree node associated with production
					// qualified-alias-member: identifier '::' simple-name

					if (Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_qualified_alias_member))
						Traverse (p_qualified_alias_member.m_identifier);
					p_qualified_alias_member.turn_inc ();
					if (Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_qualified_alias_member))
						Traverse (p_qualified_alias_member.m_simple_name);
					p_qualified_alias_member.turn_inc ();
					Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_qualified_alias_member);
				break;
			}
			Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_qualified_alias_member);
			p_qualified_alias_member.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule qualified-alias-member
		//

		public void TraverseCommon (qualified_alias_member p_qualified_alias_member)
		{
			qualified_alias_member.production_kind kind = (qualified_alias_member.production_kind) p_qualified_alias_member.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_qualified_alias_member))
			switch (kind)
			{
				case qualified_alias_member.production_kind.g_qualified_alias_member_1:
					// traverse syntax tree node associated with production
					// qualified-alias-member: identifier '::' simple-name

						TraverseCommon (p_qualified_alias_member.m_identifier);
						TraverseCommon (p_qualified_alias_member.m_member_op);
						TraverseCommon (p_qualified_alias_member.m_simple_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_qualified_alias_member);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule qualified-alias-member

		//
		// create syntax tree node associated with production
		// qualified-alias-member: identifier '::' simple-name

		//

		public qualified_alias_member qualified_alias_member_1 (identifier p_identifier, SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			qualified_alias_member p_qualified_alias_member_ref = new qualified_alias_member(p_identifier, p_token, p_simple_name);
			p_identifier.parent = p_qualified_alias_member_ref;
			p_token.parent = p_qualified_alias_member_ref;
			p_simple_name.parent = p_qualified_alias_member_ref;
			Raise_qualified_alias_member_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, qualified_alias_member.production_kind.g_qualified_alias_member_1, p_qualified_alias_member_ref);
			return p_qualified_alias_member_ref;
		}
		#endregion
	};
}
