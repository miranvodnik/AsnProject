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
	// class associated with syntax rule member-name
	//

	[DataContract]
	public class	member_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-name
		{
			g_member_name_1 = 1,	// identifier

			g_member_name_2 = 2,	// interface-type '.' identifier

		};
		#endregion
		#region production markers associated with the syntax rule member-name

		// markers associated with production: member-name -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: member-name -> interface-type '.' identifier

		public enum production_marker_2 : ushort
		{
			m_interface_type,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-name

		// Constructor declaration(s) associated with production(s) of syntax rule member-name

		//
		// Constructor associated with the following production(s)
		// member-name -> identifier

		//

		public member_name (identifier p_identifier) : base ((uint) ProductionID._member_name_ID, (uint) production_kind.g_member_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// member-name -> interface-type '.' identifier

		//

		public member_name (interface_type p_interface_type, SyntaxTreeToken p_token, identifier p_identifier) : base ((uint) ProductionID._member_name_ID, (uint) production_kind.g_member_name_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_interface_type = p_interface_type;
			children[1] = m_dot = p_token;
			children[2] = m_identifier = p_identifier;
		}

		public member_name () { }

		// Copy constructor

		public member_name (member_name p_member_name) : base (p_member_name.id, p_member_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_name.appInfo;
			switch ((production_kind) p_member_name.kind)
			{
				case production_kind.g_member_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_member_name.m_identifier != null) ? new identifier (p_member_name.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_member_name_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_interface_type = (p_member_name.m_interface_type != null) ? new interface_type (p_member_name.m_interface_type) : null) != null) m_interface_type.parent = this;
					if ((children [1] = m_dot = (p_member_name.m_dot != null) ? new SyntaxTreeToken (p_member_name.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_identifier = (p_member_name.m_identifier != null) ? new identifier (p_member_name.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_interface_type?.Dispose ();
			m_dot?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-name

		// Content changing function(s) associated with production(s) of syntax rule member-name

		//
		// Content changing function associated with following production(s)
		// member-name -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-name -> interface-type '.' identifier

		//

		public void change(interface_type p_interface_type, SyntaxTreeToken p_token, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_name_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_interface_type = p_interface_type;
			children [1] = m_dot = p_token;
			children [2] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_interface_type != null) && m_interface_type.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-name

		//
		// emit production tree node associated with any production of syntax rule member-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_member_name_1:
					// emit syntax tree node associated with production
					// member-name: identifier

					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_member_name_2:
					// emit syntax tree node associated with production
					// member-name: interface-type '.' identifier

					s += m_interface_type.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "member_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_member_name_1:
					// emit syntax tree node associated with production
					// member-name: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_name_2:
					// emit syntax tree node associated with production
					// member-name: interface-type '.' identifier

					s += m_interface_type.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			member_name.production_kind kind = (member_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case member_name.production_kind.g_member_name_1:
					// traverse syntax tree node associated with production
					// member-name: identifier

						m_identifier.Visit (visitor, appData);
				break;
				case member_name.production_kind.g_member_name_2:
					// traverse syntax tree node associated with production
					// member-name: interface-type '.' identifier

						m_interface_type.Visit (visitor, appData);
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
			m_interface_type?.reparent (this);
			m_dot?.reparent (this);
		}

		//
		// initialize object associated with syntax rule member-name
		//

		public void _init ()
		{
			m_identifier = null;
			m_interface_type = null;
			m_dot = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-name

		// counter of all nodes associated with syntax rule member-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-name
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_interface_type")] public interface_type m_interface_type { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-name

		// delegate function (callback) prototype associated with syntax rule member-name
		public delegate bool member_name_Callback (SyntaxTreeCallbackReason reason, member_name.production_kind kind, member_name p_member_name);

		// event associated with syntax rule member-name
		public event member_name_Callback member_name_Event;

		// event trigger associated with syntax rule member-name
		public bool Raise_member_name_Event (SyntaxTreeCallbackReason reason, member_name.production_kind kind, member_name p_member_name)
		{
			bool? status = member_name_Event?.Invoke (reason, kind, p_member_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-name
		//
		// traverse syntax tree node associated with any production of syntax rule member-name
		//

		public void Traverse (member_name p_member_name)
		{
			if (p_member_name.isLocked())
				return;
			p_member_name.dolock();
			member_name.production_kind kind = (member_name.production_kind) p_member_name.kind;
			p_member_name.turn_reset ();
			if (Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_member_name))
			switch (kind)
			{
				case member_name.production_kind.g_member_name_1:
					// traverse syntax tree node associated with production
					// member-name: identifier

					if (Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_name))
						Traverse (p_member_name.m_identifier);
					p_member_name.turn_inc ();
					Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_name);
				break;
				case member_name.production_kind.g_member_name_2:
					// traverse syntax tree node associated with production
					// member-name: interface-type '.' identifier

					if (Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_name))
						Traverse (p_member_name.m_interface_type);
					p_member_name.turn_inc ();
					if (Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_name))
						Traverse (p_member_name.m_identifier);
					p_member_name.turn_inc ();
					Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_name);
				break;
			}
			Raise_member_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_member_name);
			p_member_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-name
		//

		public void TraverseCommon (member_name p_member_name)
		{
			member_name.production_kind kind = (member_name.production_kind) p_member_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_member_name))
			switch (kind)
			{
				case member_name.production_kind.g_member_name_1:
					// traverse syntax tree node associated with production
					// member-name: identifier

						TraverseCommon (p_member_name.m_identifier);
				break;
				case member_name.production_kind.g_member_name_2:
					// traverse syntax tree node associated with production
					// member-name: interface-type '.' identifier

						TraverseCommon (p_member_name.m_interface_type);
						TraverseCommon (p_member_name.m_dot);
						TraverseCommon (p_member_name.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_member_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-name

		//
		// create syntax tree node associated with production
		// member-name: identifier

		//

		public member_name member_name_1 (identifier p_identifier)
		{
			member_name p_member_name_ref = new member_name(p_identifier);
			p_identifier.parent = p_member_name_ref;
			Raise_member_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_name.production_kind.g_member_name_1, p_member_name_ref);
			return p_member_name_ref;
		}

		//
		// create syntax tree node associated with production
		// member-name: interface-type '.' identifier

		//

		public member_name member_name_2 (interface_type p_interface_type, SyntaxTreeToken p_token, identifier p_identifier)
		{
			member_name p_member_name_ref = new member_name(p_interface_type, p_token, p_identifier);
			p_interface_type.parent = p_member_name_ref;
			p_token.parent = p_member_name_ref;
			p_identifier.parent = p_member_name_ref;
			Raise_member_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_name.production_kind.g_member_name_2, p_member_name_ref);
			return p_member_name_ref;
		}
		#endregion
	};
}
