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
	// class associated with syntax rule struct-interfaces
	//

	[DataContract]
	public class	struct_interfaces : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-interfaces
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-interfaces
		{
			g_struct_interfaces_1 = 1,	// ':' interface-type-list

		};
		#endregion
		#region production markers associated with the syntax rule struct-interfaces

		// markers associated with production: struct-interfaces -> ':' interface-type-list

		public enum production_marker_1 : ushort
		{
			m_interface_type_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-interfaces

		// Constructor declaration(s) associated with production(s) of syntax rule struct-interfaces

		//
		// Constructor associated with the following production(s)
		// struct-interfaces -> ':' interface-type-list

		//

		public struct_interfaces (SyntaxTreeToken p_token, interface_type_list p_interface_type_list) : base ((uint) ProductionID._struct_interfaces_ID, (uint) production_kind.g_struct_interfaces_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_interface_type_list = p_interface_type_list;
		}

		public struct_interfaces () { }

		// Copy constructor

		public struct_interfaces (struct_interfaces p_struct_interfaces) : base (p_struct_interfaces.id, p_struct_interfaces.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_interfaces.appInfo;
			switch ((production_kind) p_struct_interfaces.kind)
			{
				case production_kind.g_struct_interfaces_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_struct_interfaces.m_colon != null) ? new SyntaxTreeToken (p_struct_interfaces.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_interface_type_list = (p_struct_interfaces.m_interface_type_list != null) ? new interface_type_list (p_struct_interfaces.m_interface_type_list) : null) != null) m_interface_type_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_interfaces" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_interfaces (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_interface_type_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-interfaces

		// Content changing function(s) associated with production(s) of syntax rule struct-interfaces

		//
		// Content changing function associated with following production(s)
		// struct-interfaces -> ':' interface-type-list

		//

		public void change(SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_interfaces_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_interface_type_list = p_interface_type_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-interfaces
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_interface_type_list != null) && m_interface_type_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-interfaces

		//
		// emit production tree node associated with any production of syntax rule struct-interfaces
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_interfaces_1:
					// emit syntax tree node associated with production
					// struct-interfaces: ':' interface-type-list

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_interface_type_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-interfaces
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_interfaces (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_interfaces_1:
					// emit syntax tree node associated with production
					// struct-interfaces: ':' interface-type-list

					s += "colon";
					s += ' ';
					s += m_interface_type_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-interfaces

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_interfaces.production_kind kind = (struct_interfaces.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_interfaces.production_kind.g_struct_interfaces_1:
					// traverse syntax tree node associated with production
					// struct-interfaces: ':' interface-type-list

						m_colon.Visit (visitor, appData);
						m_interface_type_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_interface_type_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-interfaces
		//

		public void _init ()
		{
			m_colon = null;
			m_interface_type_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-interfaces

		// counter of all nodes associated with syntax rule struct-interfaces
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-interfaces
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_interface_type_list")] public interface_type_list m_interface_type_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-interfaces

		// delegate function (callback) prototype associated with syntax rule struct-interfaces
		public delegate bool struct_interfaces_Callback (SyntaxTreeCallbackReason reason, struct_interfaces.production_kind kind, struct_interfaces p_struct_interfaces);

		// event associated with syntax rule struct-interfaces
		public event struct_interfaces_Callback struct_interfaces_Event;

		// event trigger associated with syntax rule struct-interfaces
		public bool Raise_struct_interfaces_Event (SyntaxTreeCallbackReason reason, struct_interfaces.production_kind kind, struct_interfaces p_struct_interfaces)
		{
			bool? status = struct_interfaces_Event?.Invoke (reason, kind, p_struct_interfaces);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-interfaces
		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces
		//

		public void Traverse (struct_interfaces p_struct_interfaces)
		{
			if (p_struct_interfaces.isLocked())
				return;
			p_struct_interfaces.dolock();
			struct_interfaces.production_kind kind = (struct_interfaces.production_kind) p_struct_interfaces.kind;
			p_struct_interfaces.turn_reset ();
			if (Raise_struct_interfaces_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_interfaces))
			switch (kind)
			{
				case struct_interfaces.production_kind.g_struct_interfaces_1:
					// traverse syntax tree node associated with production
					// struct-interfaces: ':' interface-type-list

					if (Raise_struct_interfaces_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_interfaces))
						Traverse (p_struct_interfaces.m_interface_type_list);
					p_struct_interfaces.turn_inc ();
					Raise_struct_interfaces_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_interfaces);
				break;
			}
			Raise_struct_interfaces_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_interfaces);
			p_struct_interfaces.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-interfaces
		//

		public void TraverseCommon (struct_interfaces p_struct_interfaces)
		{
			struct_interfaces.production_kind kind = (struct_interfaces.production_kind) p_struct_interfaces.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_interfaces))
			switch (kind)
			{
				case struct_interfaces.production_kind.g_struct_interfaces_1:
					// traverse syntax tree node associated with production
					// struct-interfaces: ':' interface-type-list

						TraverseCommon (p_struct_interfaces.m_colon);
						TraverseCommon (p_struct_interfaces.m_interface_type_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_interfaces);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-interfaces

		//
		// create syntax tree node associated with production
		// struct-interfaces: ':' interface-type-list

		//

		public struct_interfaces struct_interfaces_1 (SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			struct_interfaces p_struct_interfaces_ref = new struct_interfaces(p_token, p_interface_type_list);
			p_token.parent = p_struct_interfaces_ref;
			p_interface_type_list.parent = p_struct_interfaces_ref;
			Raise_struct_interfaces_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_interfaces.production_kind.g_struct_interfaces_1, p_struct_interfaces_ref);
			return p_struct_interfaces_ref;
		}
		#endregion
	};
}
