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
	// class associated with syntax rule buffer-element-type
	//

	[DataContract]
	public class	buffer_element_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule buffer-element-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule buffer-element-type
		{
			g_buffer_element_type_1 = 1,	// type

		};
		#endregion
		#region production markers associated with the syntax rule buffer-element-type

		// markers associated with production: buffer-element-type -> type

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule buffer-element-type

		// Constructor declaration(s) associated with production(s) of syntax rule buffer-element-type

		//
		// Constructor associated with the following production(s)
		// buffer-element-type -> type

		//

		public buffer_element_type (type p_type) : base ((uint) ProductionID._buffer_element_type_ID, (uint) production_kind.g_buffer_element_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type = p_type;
		}

		public buffer_element_type () { }

		// Copy constructor

		public buffer_element_type (buffer_element_type p_buffer_element_type) : base (p_buffer_element_type.id, p_buffer_element_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_buffer_element_type.appInfo;
			switch ((production_kind) p_buffer_element_type.kind)
			{
				case production_kind.g_buffer_element_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type = (p_buffer_element_type.m_type != null) ? new type (p_buffer_element_type.m_type) : null) != null) m_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "buffer_element_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new buffer_element_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule buffer-element-type

		// Content changing function(s) associated with production(s) of syntax rule buffer-element-type

		//
		// Content changing function associated with following production(s)
		// buffer-element-type -> type

		//

		public void change(type p_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_buffer_element_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type = p_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule buffer-element-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule buffer-element-type

		//
		// emit production tree node associated with any production of syntax rule buffer-element-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_buffer_element_type_1:
					// emit syntax tree node associated with production
					// buffer-element-type: type

					s += m_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule buffer-element-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "buffer_element_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_buffer_element_type_1:
					// emit syntax tree node associated with production
					// buffer-element-type: type

					s += m_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule buffer-element-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule buffer-element-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			buffer_element_type.production_kind kind = (buffer_element_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case buffer_element_type.production_kind.g_buffer_element_type_1:
					// traverse syntax tree node associated with production
					// buffer-element-type: type

						m_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule buffer-element-type
		//

		public void _init ()
		{
			m_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule buffer-element-type

		// counter of all nodes associated with syntax rule buffer-element-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule buffer-element-type
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule buffer-element-type

		// delegate function (callback) prototype associated with syntax rule buffer-element-type
		public delegate bool buffer_element_type_Callback (SyntaxTreeCallbackReason reason, buffer_element_type.production_kind kind, buffer_element_type p_buffer_element_type);

		// event associated with syntax rule buffer-element-type
		public event buffer_element_type_Callback buffer_element_type_Event;

		// event trigger associated with syntax rule buffer-element-type
		public bool Raise_buffer_element_type_Event (SyntaxTreeCallbackReason reason, buffer_element_type.production_kind kind, buffer_element_type p_buffer_element_type)
		{
			bool? status = buffer_element_type_Event?.Invoke (reason, kind, p_buffer_element_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule buffer-element-type
		//
		// traverse syntax tree node associated with any production of syntax rule buffer-element-type
		//

		public void Traverse (buffer_element_type p_buffer_element_type)
		{
			if (p_buffer_element_type.isLocked())
				return;
			p_buffer_element_type.dolock();
			buffer_element_type.production_kind kind = (buffer_element_type.production_kind) p_buffer_element_type.kind;
			p_buffer_element_type.turn_reset ();
			if (Raise_buffer_element_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_buffer_element_type))
			switch (kind)
			{
				case buffer_element_type.production_kind.g_buffer_element_type_1:
					// traverse syntax tree node associated with production
					// buffer-element-type: type

					if (Raise_buffer_element_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_buffer_element_type))
						Traverse (p_buffer_element_type.m_type);
					p_buffer_element_type.turn_inc ();
					Raise_buffer_element_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_buffer_element_type);
				break;
			}
			Raise_buffer_element_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_buffer_element_type);
			p_buffer_element_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule buffer-element-type
		//

		public void TraverseCommon (buffer_element_type p_buffer_element_type)
		{
			buffer_element_type.production_kind kind = (buffer_element_type.production_kind) p_buffer_element_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_buffer_element_type))
			switch (kind)
			{
				case buffer_element_type.production_kind.g_buffer_element_type_1:
					// traverse syntax tree node associated with production
					// buffer-element-type: type

						TraverseCommon (p_buffer_element_type.m_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_buffer_element_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule buffer-element-type

		//
		// create syntax tree node associated with production
		// buffer-element-type: type

		//

		public buffer_element_type buffer_element_type_1 (type p_type)
		{
			buffer_element_type p_buffer_element_type_ref = new buffer_element_type(p_type);
			p_type.parent = p_buffer_element_type_ref;
			Raise_buffer_element_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, buffer_element_type.production_kind.g_buffer_element_type_1, p_buffer_element_type_ref);
			return p_buffer_element_type_ref;
		}
		#endregion
	};
}
