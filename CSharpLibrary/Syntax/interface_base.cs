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
	// class associated with syntax rule interface-base
	//

	[DataContract]
	public class	interface_base : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-base
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-base
		{
			g_interface_base_1 = 1,	// ':' interface-type-list

		};
		#endregion
		#region production markers associated with the syntax rule interface-base

		// markers associated with production: interface-base -> ':' interface-type-list

		public enum production_marker_1 : ushort
		{
			m_interface_type_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-base

		// Constructor declaration(s) associated with production(s) of syntax rule interface-base

		//
		// Constructor associated with the following production(s)
		// interface-base -> ':' interface-type-list

		//

		public interface_base (SyntaxTreeToken p_token, interface_type_list p_interface_type_list) : base ((uint) ProductionID._interface_base_ID, (uint) production_kind.g_interface_base_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_interface_type_list = p_interface_type_list;
		}

		public interface_base () { }

		// Copy constructor

		public interface_base (interface_base p_interface_base) : base (p_interface_base.id, p_interface_base.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_base.appInfo;
			switch ((production_kind) p_interface_base.kind)
			{
				case production_kind.g_interface_base_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_interface_base.m_colon != null) ? new SyntaxTreeToken (p_interface_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_interface_type_list = (p_interface_base.m_interface_type_list != null) ? new interface_type_list (p_interface_base.m_interface_type_list) : null) != null) m_interface_type_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_base" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_base (this); }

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
		#region Content changing and inclusion checking methods associated with the syntax rule interface-base

		// Content changing function(s) associated with production(s) of syntax rule interface-base

		//
		// Content changing function associated with following production(s)
		// interface-base -> ':' interface-type-list

		//

		public void change(SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_base_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_interface_type_list = p_interface_type_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-base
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
		#region Syntax tree emit methods associated with the syntax rule interface-base

		//
		// emit production tree node associated with any production of syntax rule interface-base
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_base_1:
					// emit syntax tree node associated with production
					// interface-base: ':' interface-type-list

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_interface_type_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-base
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_base (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_base_1:
					// emit syntax tree node associated with production
					// interface-base: ':' interface-type-list

					s += "colon";
					s += ' ';
					s += m_interface_type_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-base

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-base with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_base.production_kind kind = (interface_base.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_base.production_kind.g_interface_base_1:
					// traverse syntax tree node associated with production
					// interface-base: ':' interface-type-list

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
		// initialize object associated with syntax rule interface-base
		//

		public void _init ()
		{
			m_colon = null;
			m_interface_type_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-base

		// counter of all nodes associated with syntax rule interface-base
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-base
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_interface_type_list")] public interface_type_list m_interface_type_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-base

		// delegate function (callback) prototype associated with syntax rule interface-base
		public delegate bool interface_base_Callback (SyntaxTreeCallbackReason reason, interface_base.production_kind kind, interface_base p_interface_base);

		// event associated with syntax rule interface-base
		public event interface_base_Callback interface_base_Event;

		// event trigger associated with syntax rule interface-base
		public bool Raise_interface_base_Event (SyntaxTreeCallbackReason reason, interface_base.production_kind kind, interface_base p_interface_base)
		{
			bool? status = interface_base_Event?.Invoke (reason, kind, p_interface_base);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-base
		//
		// traverse syntax tree node associated with any production of syntax rule interface-base
		//

		public void Traverse (interface_base p_interface_base)
		{
			if (p_interface_base.isLocked())
				return;
			p_interface_base.dolock();
			interface_base.production_kind kind = (interface_base.production_kind) p_interface_base.kind;
			p_interface_base.turn_reset ();
			if (Raise_interface_base_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_base))
			switch (kind)
			{
				case interface_base.production_kind.g_interface_base_1:
					// traverse syntax tree node associated with production
					// interface-base: ':' interface-type-list

					if (Raise_interface_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_base))
						Traverse (p_interface_base.m_interface_type_list);
					p_interface_base.turn_inc ();
					Raise_interface_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_base);
				break;
			}
			Raise_interface_base_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_base);
			p_interface_base.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-base
		//

		public void TraverseCommon (interface_base p_interface_base)
		{
			interface_base.production_kind kind = (interface_base.production_kind) p_interface_base.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_base))
			switch (kind)
			{
				case interface_base.production_kind.g_interface_base_1:
					// traverse syntax tree node associated with production
					// interface-base: ':' interface-type-list

						TraverseCommon (p_interface_base.m_colon);
						TraverseCommon (p_interface_base.m_interface_type_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_base);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-base

		//
		// create syntax tree node associated with production
		// interface-base: ':' interface-type-list

		//

		public interface_base interface_base_1 (SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			interface_base p_interface_base_ref = new interface_base(p_token, p_interface_type_list);
			p_token.parent = p_interface_base_ref;
			p_interface_type_list.parent = p_interface_base_ref;
			Raise_interface_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_base.production_kind.g_interface_base_1, p_interface_base_ref);
			return p_interface_base_ref;
		}
		#endregion
	};
}
