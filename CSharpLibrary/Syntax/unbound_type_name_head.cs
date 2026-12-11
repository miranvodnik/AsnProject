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
	// class associated with syntax rule unbound-type-name-head
	//

	[DataContract]
	public class	unbound_type_name_head : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unbound-type-name-head
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unbound-type-name-head
		{
			g_unbound_type_name_head_1 = 1,	// identifier

			g_unbound_type_name_head_2 = 2,	// identifier '::' identifier

			g_unbound_type_name_head_3 = 3,	// unbound-type-name '.' identifier

		};
		#endregion
		#region production markers associated with the syntax rule unbound-type-name-head

		// markers associated with production: unbound-type-name-head -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: unbound-type-name-head -> identifier '::' identifier

		public enum production_marker_2 : ushort
		{
			m_identifier,
			m_identifier_1,
			final
		};

		// markers associated with production: unbound-type-name-head -> unbound-type-name '.' identifier

		public enum production_marker_3 : ushort
		{
			m_unbound_type_name,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unbound-type-name-head

		// Constructor declaration(s) associated with production(s) of syntax rule unbound-type-name-head

		//
		// Constructor associated with the following production(s)
		// unbound-type-name-head -> identifier

		//

		public unbound_type_name_head (identifier p_identifier) : base ((uint) ProductionID._unbound_type_name_head_ID, (uint) production_kind.g_unbound_type_name_head_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// unbound-type-name-head -> identifier '::' identifier

		//

		public unbound_type_name_head (identifier p_identifier, SyntaxTreeToken p_token, identifier p_identifier_1) : base ((uint) ProductionID._unbound_type_name_head_ID, (uint) production_kind.g_unbound_type_name_head_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_member_op = p_token;
			children[2] = m_identifier_1 = p_identifier_1;
		}

		//
		// Constructor associated with the following production(s)
		// unbound-type-name-head -> unbound-type-name '.' identifier

		//

		public unbound_type_name_head (unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token, identifier p_identifier) : base ((uint) ProductionID._unbound_type_name_head_ID, (uint) production_kind.g_unbound_type_name_head_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_unbound_type_name = p_unbound_type_name;
			children[1] = m_dot = p_token;
			children[2] = m_identifier = p_identifier;
		}

		public unbound_type_name_head () { }

		// Copy constructor

		public unbound_type_name_head (unbound_type_name_head p_unbound_type_name_head) : base (p_unbound_type_name_head.id, p_unbound_type_name_head.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unbound_type_name_head.appInfo;
			switch ((production_kind) p_unbound_type_name_head.kind)
			{
				case production_kind.g_unbound_type_name_head_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_unbound_type_name_head.m_identifier != null) ? new identifier (p_unbound_type_name_head.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_unbound_type_name_head_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_unbound_type_name_head.m_identifier != null) ? new identifier (p_unbound_type_name_head.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_member_op = (p_unbound_type_name_head.m_member_op != null) ? new SyntaxTreeToken (p_unbound_type_name_head.m_member_op) : null) != null) m_member_op.parent = this;
					if ((children [2] = m_identifier_1 = (p_unbound_type_name_head.m_identifier_1 != null) ? new identifier (p_unbound_type_name_head.m_identifier_1) : null) != null) m_identifier_1.parent = this;
					break;
				case production_kind.g_unbound_type_name_head_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_unbound_type_name = (p_unbound_type_name_head.m_unbound_type_name != null) ? new unbound_type_name (p_unbound_type_name_head.m_unbound_type_name) : null) != null) m_unbound_type_name.parent = this;
					if ((children [1] = m_dot = (p_unbound_type_name_head.m_dot != null) ? new SyntaxTreeToken (p_unbound_type_name_head.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_identifier = (p_unbound_type_name_head.m_identifier != null) ? new identifier (p_unbound_type_name_head.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unbound_type_name_head" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unbound_type_name_head (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_identifier_1?.Dispose ();
			m_member_op?.Dispose ();
			m_unbound_type_name?.Dispose ();
			m_dot?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unbound-type-name-head

		// Content changing function(s) associated with production(s) of syntax rule unbound-type-name-head

		//
		// Content changing function associated with following production(s)
		// unbound-type-name-head -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_unbound_type_name_head_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unbound-type-name-head -> identifier '::' identifier

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, identifier p_identifier_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_unbound_type_name_head_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_member_op = p_token;
			children [2] = m_identifier_1 = p_identifier_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unbound-type-name-head -> unbound-type-name '.' identifier

		//

		public void change(unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_unbound_type_name_head_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_unbound_type_name = p_unbound_type_name;
			children [1] = m_dot = p_token;
			children [2] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unbound-type-name-head
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_identifier_1 != null) && m_identifier_1.checkInclusion (element) ||
				(m_member_op != null) && m_member_op.checkInclusion (element) ||
				(m_unbound_type_name != null) && m_unbound_type_name.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unbound-type-name-head

		//
		// emit production tree node associated with any production of syntax rule unbound-type-name-head
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unbound_type_name_head_1:
					// emit syntax tree node associated with production
					// unbound-type-name-head: identifier

					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_unbound_type_name_head_2:
					// emit syntax tree node associated with production
					// unbound-type-name-head: identifier '::' identifier

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_member_op.Emit (depth - 1);
					s += " ";
					s += m_identifier_1.Emit (depth - 1);
				break;
				case production_kind.g_unbound_type_name_head_3:
					// emit syntax tree node associated with production
					// unbound-type-name-head: unbound-type-name '.' identifier

					s += m_unbound_type_name.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unbound-type-name-head
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unbound_type_name_head (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unbound_type_name_head_1:
					// emit syntax tree node associated with production
					// unbound-type-name-head: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unbound_type_name_head_2:
					// emit syntax tree node associated with production
					// unbound-type-name-head: identifier '::' identifier

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "member_op";
					s += ' ';
					s += m_identifier_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_unbound_type_name_head_3:
					// emit syntax tree node associated with production
					// unbound-type-name-head: unbound-type-name '.' identifier

					s += m_unbound_type_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += "dot";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unbound-type-name-head

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name-head with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unbound_type_name_head.production_kind kind = (unbound_type_name_head.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_1:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier

						m_identifier.Visit (visitor, appData);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_2:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier '::' identifier

						m_identifier.Visit (visitor, appData);
						m_member_op.Visit (visitor, appData);
						m_identifier_1.Visit (visitor, appData);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_3:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: unbound-type-name '.' identifier

						m_unbound_type_name.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_identifier_1?.reparent (this);

			m_member_op?.reparent (this);
			m_unbound_type_name?.reparent (this);
			m_dot?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unbound-type-name-head
		//

		public void _init ()
		{
			m_identifier = null;
			m_identifier_1 = null;
			m_member_op = null;
			m_unbound_type_name = null;
			m_dot = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unbound-type-name-head

		// counter of all nodes associated with syntax rule unbound-type-name-head
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unbound-type-name-head
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_identifier_1")] public identifier m_identifier_1 { get; private set; }
		[DataMember (Name = "m_member_op")] public SyntaxTreeToken m_member_op { get; private set; }
		[DataMember (Name = "m_unbound_type_name")] public unbound_type_name m_unbound_type_name { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unbound-type-name-head

		// delegate function (callback) prototype associated with syntax rule unbound-type-name-head
		public delegate bool unbound_type_name_head_Callback (SyntaxTreeCallbackReason reason, unbound_type_name_head.production_kind kind, unbound_type_name_head p_unbound_type_name_head);

		// event associated with syntax rule unbound-type-name-head
		public event unbound_type_name_head_Callback unbound_type_name_head_Event;

		// event trigger associated with syntax rule unbound-type-name-head
		public bool Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason reason, unbound_type_name_head.production_kind kind, unbound_type_name_head p_unbound_type_name_head)
		{
			bool? status = unbound_type_name_head_Event?.Invoke (reason, kind, p_unbound_type_name_head);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unbound-type-name-head
		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name-head
		//

		public void Traverse (unbound_type_name_head p_unbound_type_name_head)
		{
			if (p_unbound_type_name_head.isLocked())
				return;
			p_unbound_type_name_head.dolock();
			unbound_type_name_head.production_kind kind = (unbound_type_name_head.production_kind) p_unbound_type_name_head.kind;
			p_unbound_type_name_head.turn_reset ();
			if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unbound_type_name_head))
			switch (kind)
			{
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_1:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier

					if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head))
						Traverse (p_unbound_type_name_head.m_identifier);
					p_unbound_type_name_head.turn_inc ();
					Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_2:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier '::' identifier

					if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head))
						Traverse (p_unbound_type_name_head.m_identifier);
					p_unbound_type_name_head.turn_inc ();
					if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head))
						Traverse (p_unbound_type_name_head.m_identifier_1);
					p_unbound_type_name_head.turn_inc ();
					Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_3:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: unbound-type-name '.' identifier

					if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head))
						Traverse (p_unbound_type_name_head.m_unbound_type_name);
					p_unbound_type_name_head.turn_inc ();
					if (Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head))
						Traverse (p_unbound_type_name_head.m_identifier);
					p_unbound_type_name_head.turn_inc ();
					Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name_head);
				break;
			}
			Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unbound_type_name_head);
			p_unbound_type_name_head.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name-head
		//

		public void TraverseCommon (unbound_type_name_head p_unbound_type_name_head)
		{
			unbound_type_name_head.production_kind kind = (unbound_type_name_head.production_kind) p_unbound_type_name_head.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unbound_type_name_head))
			switch (kind)
			{
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_1:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier

						TraverseCommon (p_unbound_type_name_head.m_identifier);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_2:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: identifier '::' identifier

						TraverseCommon (p_unbound_type_name_head.m_identifier);
						TraverseCommon (p_unbound_type_name_head.m_member_op);
						TraverseCommon (p_unbound_type_name_head.m_identifier_1);
				break;
				case unbound_type_name_head.production_kind.g_unbound_type_name_head_3:
					// traverse syntax tree node associated with production
					// unbound-type-name-head: unbound-type-name '.' identifier

						TraverseCommon (p_unbound_type_name_head.m_unbound_type_name);
						TraverseCommon (p_unbound_type_name_head.m_dot);
						TraverseCommon (p_unbound_type_name_head.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unbound_type_name_head);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unbound-type-name-head

		//
		// create syntax tree node associated with production
		// unbound-type-name-head: identifier

		//

		public unbound_type_name_head unbound_type_name_head_1 (identifier p_identifier)
		{
			unbound_type_name_head p_unbound_type_name_head_ref = new unbound_type_name_head(p_identifier);
			p_identifier.parent = p_unbound_type_name_head_ref;
			Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unbound_type_name_head.production_kind.g_unbound_type_name_head_1, p_unbound_type_name_head_ref);
			return p_unbound_type_name_head_ref;
		}

		//
		// create syntax tree node associated with production
		// unbound-type-name-head: identifier '::' identifier

		//

		public unbound_type_name_head unbound_type_name_head_2 (identifier p_identifier, SyntaxTreeToken p_token, identifier p_identifier_1)
		{
			unbound_type_name_head p_unbound_type_name_head_ref = new unbound_type_name_head(p_identifier, p_token, p_identifier_1);
			p_identifier.parent = p_unbound_type_name_head_ref;
			p_token.parent = p_unbound_type_name_head_ref;
			p_identifier_1.parent = p_unbound_type_name_head_ref;
			Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unbound_type_name_head.production_kind.g_unbound_type_name_head_2, p_unbound_type_name_head_ref);
			return p_unbound_type_name_head_ref;
		}

		//
		// create syntax tree node associated with production
		// unbound-type-name-head: unbound-type-name '.' identifier

		//

		public unbound_type_name_head unbound_type_name_head_3 (unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token, identifier p_identifier)
		{
			unbound_type_name_head p_unbound_type_name_head_ref = new unbound_type_name_head(p_unbound_type_name, p_token, p_identifier);
			p_unbound_type_name.parent = p_unbound_type_name_head_ref;
			p_token.parent = p_unbound_type_name_head_ref;
			p_identifier.parent = p_unbound_type_name_head_ref;
			Raise_unbound_type_name_head_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unbound_type_name_head.production_kind.g_unbound_type_name_head_3, p_unbound_type_name_head_ref);
			return p_unbound_type_name_head_ref;
		}
		#endregion
	};
}
