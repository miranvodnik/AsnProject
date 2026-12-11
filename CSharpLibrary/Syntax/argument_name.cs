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
	// class associated with syntax rule argument-name
	//

	[DataContract]
	public class	argument_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule argument-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule argument-name
		{
			g_argument_name_1 = 1,	// identifier ':'

		};
		#endregion
		#region production markers associated with the syntax rule argument-name

		// markers associated with production: argument-name -> identifier ':'

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule argument-name

		// Constructor declaration(s) associated with production(s) of syntax rule argument-name

		//
		// Constructor associated with the following production(s)
		// argument-name -> identifier ':'

		//

		public argument_name (identifier p_identifier, SyntaxTreeToken p_token) : base ((uint) ProductionID._argument_name_ID, (uint) production_kind.g_argument_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_identifier = p_identifier;
			children[1] = m_colon = p_token;
		}

		public argument_name () { }

		// Copy constructor

		public argument_name (argument_name p_argument_name) : base (p_argument_name.id, p_argument_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_argument_name.appInfo;
			switch ((production_kind) p_argument_name.kind)
			{
				case production_kind.g_argument_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_identifier = (p_argument_name.m_identifier != null) ? new identifier (p_argument_name.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_colon = (p_argument_name.m_colon != null) ? new SyntaxTreeToken (p_argument_name.m_colon) : null) != null) m_colon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "argument_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new argument_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_colon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule argument-name

		// Content changing function(s) associated with production(s) of syntax rule argument-name

		//
		// Content changing function associated with following production(s)
		// argument-name -> identifier ':'

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_identifier = p_identifier;
			children [1] = m_colon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule argument-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule argument-name

		//
		// emit production tree node associated with any production of syntax rule argument-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_argument_name_1:
					// emit syntax tree node associated with production
					// argument-name: identifier ':'

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule argument-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "argument_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_argument_name_1:
					// emit syntax tree node associated with production
					// argument-name: identifier ':'

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule argument-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule argument-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			argument_name.production_kind kind = (argument_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case argument_name.production_kind.g_argument_name_1:
					// traverse syntax tree node associated with production
					// argument-name: identifier ':'

						m_identifier.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_colon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule argument-name
		//

		public void _init ()
		{
			m_identifier = null;
			m_colon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule argument-name

		// counter of all nodes associated with syntax rule argument-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule argument-name
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule argument-name

		// delegate function (callback) prototype associated with syntax rule argument-name
		public delegate bool argument_name_Callback (SyntaxTreeCallbackReason reason, argument_name.production_kind kind, argument_name p_argument_name);

		// event associated with syntax rule argument-name
		public event argument_name_Callback argument_name_Event;

		// event trigger associated with syntax rule argument-name
		public bool Raise_argument_name_Event (SyntaxTreeCallbackReason reason, argument_name.production_kind kind, argument_name p_argument_name)
		{
			bool? status = argument_name_Event?.Invoke (reason, kind, p_argument_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule argument-name
		//
		// traverse syntax tree node associated with any production of syntax rule argument-name
		//

		public void Traverse (argument_name p_argument_name)
		{
			if (p_argument_name.isLocked())
				return;
			p_argument_name.dolock();
			argument_name.production_kind kind = (argument_name.production_kind) p_argument_name.kind;
			p_argument_name.turn_reset ();
			if (Raise_argument_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_argument_name))
			switch (kind)
			{
				case argument_name.production_kind.g_argument_name_1:
					// traverse syntax tree node associated with production
					// argument-name: identifier ':'

					if (Raise_argument_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_name))
						Traverse (p_argument_name.m_identifier);
					p_argument_name.turn_inc ();
					Raise_argument_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_name);
				break;
			}
			Raise_argument_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_argument_name);
			p_argument_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule argument-name
		//

		public void TraverseCommon (argument_name p_argument_name)
		{
			argument_name.production_kind kind = (argument_name.production_kind) p_argument_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_argument_name))
			switch (kind)
			{
				case argument_name.production_kind.g_argument_name_1:
					// traverse syntax tree node associated with production
					// argument-name: identifier ':'

						TraverseCommon (p_argument_name.m_identifier);
						TraverseCommon (p_argument_name.m_colon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_argument_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule argument-name

		//
		// create syntax tree node associated with production
		// argument-name: identifier ':'

		//

		public argument_name argument_name_1 (identifier p_identifier, SyntaxTreeToken p_token)
		{
			argument_name p_argument_name_ref = new argument_name(p_identifier, p_token);
			p_identifier.parent = p_argument_name_ref;
			p_token.parent = p_argument_name_ref;
			Raise_argument_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_name.production_kind.g_argument_name_1, p_argument_name_ref);
			return p_argument_name_ref;
		}
		#endregion
	};
}
