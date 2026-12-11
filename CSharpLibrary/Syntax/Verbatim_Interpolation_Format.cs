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
	// class associated with syntax rule Verbatim-Interpolation-Format
	//

	[DataContract]
	public class	Verbatim_Interpolation_Format : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Verbatim-Interpolation-Format
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Verbatim-Interpolation-Format
		{
			g_Verbatim_Interpolation_Format_1 = 1,	// ':' Verbatim-Interpolation-Format-body

		};
		#endregion
		#region production markers associated with the syntax rule Verbatim-Interpolation-Format

		// markers associated with production: Verbatim-Interpolation-Format -> ':' Verbatim-Interpolation-Format-body

		public enum production_marker_1 : ushort
		{
			m_Verbatim_Interpolation_Format_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Verbatim-Interpolation-Format

		// Constructor declaration(s) associated with production(s) of syntax rule Verbatim-Interpolation-Format

		//
		// Constructor associated with the following production(s)
		// Verbatim-Interpolation-Format -> ':' Verbatim-Interpolation-Format-body

		//

		public Verbatim_Interpolation_Format (SyntaxTreeToken p_token, Verbatim_Interpolation_Format_body p_Verbatim_Interpolation_Format_body) : base ((uint) ProductionID._Verbatim_Interpolation_Format_ID, (uint) production_kind.g_Verbatim_Interpolation_Format_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_Verbatim_Interpolation_Format_body = p_Verbatim_Interpolation_Format_body;
		}

		public Verbatim_Interpolation_Format () { }

		// Copy constructor

		public Verbatim_Interpolation_Format (Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format) : base (p_Verbatim_Interpolation_Format.id, p_Verbatim_Interpolation_Format.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Verbatim_Interpolation_Format.appInfo;
			switch ((production_kind) p_Verbatim_Interpolation_Format.kind)
			{
				case production_kind.g_Verbatim_Interpolation_Format_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_Verbatim_Interpolation_Format.m_colon != null) ? new SyntaxTreeToken (p_Verbatim_Interpolation_Format.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_Verbatim_Interpolation_Format_body = (p_Verbatim_Interpolation_Format.m_Verbatim_Interpolation_Format_body != null) ? new Verbatim_Interpolation_Format_body (p_Verbatim_Interpolation_Format.m_Verbatim_Interpolation_Format_body) : null) != null) m_Verbatim_Interpolation_Format_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Verbatim_Interpolation_Format" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Verbatim_Interpolation_Format (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_Verbatim_Interpolation_Format_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Verbatim-Interpolation-Format

		// Content changing function(s) associated with production(s) of syntax rule Verbatim-Interpolation-Format

		//
		// Content changing function associated with following production(s)
		// Verbatim-Interpolation-Format -> ':' Verbatim-Interpolation-Format-body

		//

		public void change(SyntaxTreeToken p_token, Verbatim_Interpolation_Format_body p_Verbatim_Interpolation_Format_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_Verbatim_Interpolation_Format_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_Verbatim_Interpolation_Format_body = p_Verbatim_Interpolation_Format_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Verbatim-Interpolation-Format
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_Verbatim_Interpolation_Format_body != null) && m_Verbatim_Interpolation_Format_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Verbatim-Interpolation-Format

		//
		// emit production tree node associated with any production of syntax rule Verbatim-Interpolation-Format
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Verbatim_Interpolation_Format_1:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_Verbatim_Interpolation_Format_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Verbatim-Interpolation-Format
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Verbatim_Interpolation_Format (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Verbatim_Interpolation_Format_1:
					// emit syntax tree node associated with production
					// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

					s += "colon";
					s += ' ';
					s += m_Verbatim_Interpolation_Format_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Verbatim-Interpolation-Format

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Verbatim_Interpolation_Format.production_kind kind = (Verbatim_Interpolation_Format.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Verbatim_Interpolation_Format.production_kind.g_Verbatim_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

						m_colon.Visit (visitor, appData);
						m_Verbatim_Interpolation_Format_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_Verbatim_Interpolation_Format_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Verbatim-Interpolation-Format
		//

		public void _init ()
		{
			m_colon = null;
			m_Verbatim_Interpolation_Format_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Verbatim-Interpolation-Format

		// counter of all nodes associated with syntax rule Verbatim-Interpolation-Format
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Verbatim-Interpolation-Format
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_Verbatim_Interpolation_Format_body")] public Verbatim_Interpolation_Format_body m_Verbatim_Interpolation_Format_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Verbatim-Interpolation-Format

		// delegate function (callback) prototype associated with syntax rule Verbatim-Interpolation-Format
		public delegate bool Verbatim_Interpolation_Format_Callback (SyntaxTreeCallbackReason reason, Verbatim_Interpolation_Format.production_kind kind, Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format);

		// event associated with syntax rule Verbatim-Interpolation-Format
		public event Verbatim_Interpolation_Format_Callback Verbatim_Interpolation_Format_Event;

		// event trigger associated with syntax rule Verbatim-Interpolation-Format
		public bool Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason reason, Verbatim_Interpolation_Format.production_kind kind, Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format)
		{
			bool? status = Verbatim_Interpolation_Format_Event?.Invoke (reason, kind, p_Verbatim_Interpolation_Format);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Verbatim-Interpolation-Format
		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format
		//

		public void Traverse (Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format)
		{
			if (p_Verbatim_Interpolation_Format.isLocked())
				return;
			p_Verbatim_Interpolation_Format.dolock();
			Verbatim_Interpolation_Format.production_kind kind = (Verbatim_Interpolation_Format.production_kind) p_Verbatim_Interpolation_Format.kind;
			p_Verbatim_Interpolation_Format.turn_reset ();
			if (Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Verbatim_Interpolation_Format))
			switch (kind)
			{
				case Verbatim_Interpolation_Format.production_kind.g_Verbatim_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

					if (Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Verbatim_Interpolation_Format))
						Traverse (p_Verbatim_Interpolation_Format.m_Verbatim_Interpolation_Format_body);
					p_Verbatim_Interpolation_Format.turn_inc ();
					Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Verbatim_Interpolation_Format);
				break;
			}
			Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Verbatim_Interpolation_Format);
			p_Verbatim_Interpolation_Format.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Verbatim-Interpolation-Format
		//

		public void TraverseCommon (Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format)
		{
			Verbatim_Interpolation_Format.production_kind kind = (Verbatim_Interpolation_Format.production_kind) p_Verbatim_Interpolation_Format.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Verbatim_Interpolation_Format))
			switch (kind)
			{
				case Verbatim_Interpolation_Format.production_kind.g_Verbatim_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

						TraverseCommon (p_Verbatim_Interpolation_Format.m_colon);
						TraverseCommon (p_Verbatim_Interpolation_Format.m_Verbatim_Interpolation_Format_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Verbatim_Interpolation_Format);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Verbatim-Interpolation-Format

		//
		// create syntax tree node associated with production
		// Verbatim-Interpolation-Format: ':' Verbatim-Interpolation-Format-body

		//

		public Verbatim_Interpolation_Format Verbatim_Interpolation_Format_1 (SyntaxTreeToken p_token, Verbatim_Interpolation_Format_body p_Verbatim_Interpolation_Format_body)
		{
			Verbatim_Interpolation_Format p_Verbatim_Interpolation_Format_ref = new Verbatim_Interpolation_Format(p_token, p_Verbatim_Interpolation_Format_body);
			p_token.parent = p_Verbatim_Interpolation_Format_ref;
			p_Verbatim_Interpolation_Format_body.parent = p_Verbatim_Interpolation_Format_ref;
			Raise_Verbatim_Interpolation_Format_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Verbatim_Interpolation_Format.production_kind.g_Verbatim_Interpolation_Format_1, p_Verbatim_Interpolation_Format_ref);
			return p_Verbatim_Interpolation_Format_ref;
		}
		#endregion
	};
}
